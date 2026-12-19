namespace DotNetMastery.Chapter11.Tests;

public class MessageTests
{
    [Fact]
    public void A_handler_failure_leaves_the_message_pending()
    {
        var inbox = new Inbox();
        inbox.Publish("ada\nship", "ship");
        Assert.Equal(1, inbox.Handle((_, _) => false));
        Assert.Equal(1, inbox.Pending);
        Assert.Equal(1, inbox.Handle((_, _) => true));
        Assert.Equal(0, inbox.Pending);
        Assert.Equal(0, inbox.Handle((_, _) => true));
    }

    [Fact]
    public void A_second_delivery_of_the_same_key_does_not_call_the_handler()
    {
        var inbox = new Inbox();
        inbox.Publish("ada\nship", "ship");
        int calls = 0;
        inbox.Handle((_, _) =>
        {
            calls++;
            return true;
        });
        inbox.Publish("ada\nship", "ship");
        Assert.Equal(0, inbox.Handle((_, _) =>
        {
            calls++;
            return true;
        }));
        Assert.Equal(1, calls);
    }

    [Fact]
    public void The_saga_accepts_only_the_next_step()
    {
        var saga = new ImportSaga();
        Assert.False(saga.Advance(ImportStep.Stored));
        Assert.Equal(ImportStep.None, saga.Step);
        Assert.True(saga.Advance(ImportStep.Received));
        Assert.True(saga.Advance(ImportStep.Stored));
        Assert.True(saga.Advance(ImportStep.Notified));
        Assert.Equal(ImportStep.Notified, saga.Step);
        Assert.False(saga.Advance(ImportStep.Received));
    }

    [Fact]
    public void Publish_rejects_a_blank_key()
    {
        var inbox = new Inbox();
        Assert.Throws<ArgumentException>(() => inbox.Publish(" ", "ship"));
    }
}
