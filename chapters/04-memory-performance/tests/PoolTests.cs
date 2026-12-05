using System.Buffers;

namespace DotNetMastery.Chapter04.Tests;

public class PoolTests
{
    [Fact]
    public void Write_preserves_bytes_across_growth()
    {
        var pool = new ExactPool();
        var buffer = new PooledBuffer(4, pool);
        buffer.Write([1, 2, 3, 4]);
        buffer.Write([5, 6]);
        Assert.Equal(6, buffer.WrittenLength);
        Assert.True(buffer.Capacity >= 6);
        var copy = new byte[6];
        buffer.CopyWritten(copy);
        Assert.Equal([1, 2, 3, 4, 5, 6], copy);
        Assert.Equal(2, pool.Rents);
        Assert.Equal(1, pool.Returns);
    }

    [Fact]
    public void Dispose_returns_once_and_rejects_a_second_call()
    {
        var pool = new ExactPool();
        var buffer = new PooledBuffer(4, pool);
        buffer.Write([9]);
        buffer.Dispose();
        Assert.Equal(1, pool.Returns);
        Assert.Equal(0, buffer.WrittenLength);
        Assert.Equal(0, buffer.Capacity);
        Assert.Throws<InvalidOperationException>(() => buffer.Dispose());
        Assert.Equal(1, pool.Returns);
        Assert.Throws<ObjectDisposedException>(() => buffer.Write([1]));
        Assert.Throws<ObjectDisposedException>(() => buffer.CopyWritten(new byte[1]));
    }

    [Fact]
    public void Constructor_rejects_a_missing_pool_or_a_non_positive_size()
    {
        Assert.Throws<ArgumentNullException>(() => new PooledBuffer(4, null!));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PooledBuffer(0, new ExactPool()));
    }

    [Fact]
    public void Shared_pool_rent_is_at_least_the_request()
    {
        byte[] rented = ArrayPool<byte>.Shared.Rent(20);
        try
        {
            Assert.True(rented.Length >= 20);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(rented);
        }
    }

    [Fact]
    public void Writing_nothing_does_not_grow_the_buffer()
    {
        var pool = new ExactPool();
        var buffer = new PooledBuffer(8, pool);
        buffer.Write([]);
        Assert.Equal(0, buffer.WrittenLength);
        Assert.Equal(8, buffer.Capacity);
        buffer.Dispose();
    }

    [Fact]
    public void Capacity_is_at_least_the_requested_minimum()
    {
        var buffer = new PooledBuffer(8, new ExactPool());
        Assert.True(buffer.Capacity >= 8);
        buffer.Dispose();
    }

    private sealed class ExactPool : ArrayPool<byte>
    {
        public int Rents { get; private set; }

        public int Returns { get; private set; }

        public override byte[] Rent(int minimumLength)
        {
            Rents++;
            return new byte[minimumLength];
        }

        public override void Return(byte[] array, bool clearArray = false)
        {
            Returns++;
            if (clearArray)
            {
                Array.Clear(array);
            }
        }
    }
}
