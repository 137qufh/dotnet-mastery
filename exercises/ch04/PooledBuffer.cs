using System.Buffers;

namespace DotNetMastery.Chapter04;

public sealed class PooledBuffer : IDisposable
{
    public PooledBuffer(int minimum, ArrayPool<byte> pool)
    {
        throw new NotImplementedException();
    }

    public int WrittenLength => throw new NotImplementedException();

    public int Capacity => throw new NotImplementedException();

    public void Write(ReadOnlySpan<byte> data)
    {
        throw new NotImplementedException();
    }

    public void CopyWritten(Span<byte> destination)
    {
        throw new NotImplementedException();
    }

    public void Dispose()
    {
        throw new NotImplementedException();
    }
}
