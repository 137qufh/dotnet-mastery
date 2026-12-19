using System.Threading.Channels;

namespace DotNetMastery.Capstone;

public sealed class ImportPump
{
    public ImportPump()
    {
        throw new NotImplementedException();
    }

    public ChannelWriter<ImportItem> Writer { get; } = null!;

    public ChannelReader<ImportItem> Reader { get; } = null!;
}

public readonly record struct ImportItem(string Owner, string Day, string Title, string Tag, string Key);
