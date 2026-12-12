using NSubstitute;

namespace DotNetMastery.Chapter08.Tests;

public class DoubleTests
{
    [Fact]
    public void A_hand_written_fake_records_the_trimmed_message()
    {
        var notifier = new RecordingNotifier();
        int sent = Publisher.Publish(notifier, "  hello  ");
        Assert.Equal(1, sent);
        Assert.Equal(["hello"], notifier.Messages);
    }

    [Fact]
    public void A_blank_message_does_not_notify()
    {
        var notifier = new RecordingNotifier();
        int sent = Publisher.Publish(notifier, "   ");
        Assert.Equal(0, sent);
        Assert.Empty(notifier.Messages);
    }

    [Fact]
    public void NSubstitute_checks_the_same_trimmed_call()
    {
        INotifier notifier = Substitute.For<INotifier>();
        int sent = Publisher.Publish(notifier, "  hello  ");
        Assert.Equal(1, sent);
        notifier.Received(1).Notify("hello");
    }

    [Fact]
    public void NSubstitute_sees_no_call_when_the_message_is_blank()
    {
        INotifier notifier = Substitute.For<INotifier>();
        Assert.Equal(0, Publisher.Publish(notifier, " "));
        notifier.DidNotReceive().Notify(Arg.Any<string>());
    }

    [Fact]
    public void A_null_notifier_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => Publisher.Publish(null!, "hello"));
    }

    [Fact]
    public void A_null_message_is_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => Publisher.Publish(new RecordingNotifier(), null!));
    }
}
