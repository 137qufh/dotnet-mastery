using System.Collections;

namespace DotNetMastery.Chapter03;

public sealed class IntBag : IEnumerable<int>
{
    public IntBag(int capacity)
    {
        throw new NotImplementedException();
    }

    public int Count => throw new NotImplementedException();

    public int Capacity => throw new NotImplementedException();

    public int At(int index)
    {
        throw new NotImplementedException();
    }

    public void Add(int value)
    {
        throw new NotImplementedException();
    }

    public Enumerator GetEnumerator()
    {
        throw new NotImplementedException();
    }

    IEnumerator<int> IEnumerable<int>.GetEnumerator()
    {
        throw new NotImplementedException();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        throw new NotImplementedException();
    }

    public struct Enumerator : IEnumerator<int>
    {
        public int Current => throw new NotImplementedException();

        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            throw new NotImplementedException();
        }

        public void Reset()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }
    }
}
