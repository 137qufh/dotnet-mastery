using System.Threading.Channels;

namespace DotNetMastery.Capstone;

public sealed class ImportPump
{
    public ImportPump()
    {
        Channel<ImportItem> channel = Channel.CreateBounded<ImportItem>(new BoundedChannelOptions(8)
        {
            FullMode = BoundedChannelFullMode.Wait,
        });
        Writer = channel.Writer;
        Reader = channel.Reader;
    }

    public ChannelWriter<ImportItem> Writer { get; }

    public ChannelReader<ImportItem> Reader { get; }
}

public readonly record struct ImportItem(string Owner, string Day, string Title, string Tag, string Key);
