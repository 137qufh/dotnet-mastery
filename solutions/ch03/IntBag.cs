using System.Collections;

namespace DotNetMastery.Chapter03;

public sealed class IntBag : IEnumerable<int>
{
    private int[] _items;
    private int _count;
    private int _version;

    public IntBag(int capacity)
    {
        if (capacity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        _items = capacity == 0 ? [] : new int[capacity];
    }

    public int Count => _count;

    public int Capacity => _items.Length;

    public int At(int index)
    {
        if ((uint)index >= (uint)_count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }

        return _items[index];
    }

    public void Add(int value)
    {
        if (_count == _items.Length)
        {
            int next = _items.Length == 0 ? 4 : _items.Length * 2;
            Array.Resize(ref _items, next);
        }

        _items[_count] = value;
        _count++;
        _version++;
    }

    public Enumerator GetEnumerator()
    {
        return new Enumerator(this);
    }

    IEnumerator<int> IEnumerable<int>.GetEnumerator()
    {
        return GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public struct Enumerator : IEnumerator<int>
    {
        private readonly IntBag _bag;
        private readonly int _version;
        private int _index;

        internal Enumerator(IntBag bag)
        {
            _bag = bag;
            _version = bag._version;
            _index = -1;
        }

        public int Current
        {
            get
            {
                if ((uint)_index >= (uint)_bag._count)
                {
                    throw new InvalidOperationException("Enumeration has not started or has finished.");
                }

                return _bag._items[_index];
            }
        }

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            if (_version != _bag._version)
            {
                throw new InvalidOperationException("Collection was modified.");
            }

            int next = _index + 1;
            if (next >= _bag._count)
            {
                return false;
            }

            _index = next;
            return true;
        }

        public void Reset()
        {
            throw new NotSupportedException();
        }

        public void Dispose()
        {
        }
    }
}
