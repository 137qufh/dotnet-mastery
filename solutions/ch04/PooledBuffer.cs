using System.Buffers;

namespace DotNetMastery.Chapter04;

public sealed class PooledBuffer : IDisposable
{
    private readonly ArrayPool<byte> _pool;
    private byte[] _buffer;
    private int _written;
    private bool _returned;

    public PooledBuffer(int minimum, ArrayPool<byte> pool)
    {
        if (pool is null)
        {
            throw new ArgumentNullException(nameof(pool));
        }

        if (minimum < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(minimum));
        }

        _pool = pool;
        _buffer = pool.Rent(minimum);
    }

    public int WrittenLength => _written;

    public int Capacity => _returned ? 0 : _buffer.Length;

    public void Write(ReadOnlySpan<byte> data)
    {
        if (_returned)
        {
            throw new ObjectDisposedException(nameof(PooledBuffer));
        }

        if (_written > _buffer.Length - data.Length)
        {
            byte[] next = _pool.Rent(_written + data.Length);
            _buffer.AsSpan(0, _written).CopyTo(next);
            _pool.Return(_buffer, clearArray: true);
            _buffer = next;
        }

        data.CopyTo(_buffer.AsSpan(_written));
        _written += data.Length;
    }

    public void CopyWritten(Span<byte> destination)
    {
        if (_returned)
        {
            throw new ObjectDisposedException(nameof(PooledBuffer));
        }

        if (destination.Length < _written)
        {
            throw new ArgumentException("Destination is shorter than the written bytes.", nameof(destination));
        }

        _buffer.AsSpan(0, _written).CopyTo(destination);
    }

    public void Dispose()
    {
        if (_returned)
        {
            throw new InvalidOperationException("The buffer was already returned to the pool.");
        }

        _returned = true;
        _pool.Return(_buffer, clearArray: true);
        _buffer = [];
        _written = 0;
    }
}
