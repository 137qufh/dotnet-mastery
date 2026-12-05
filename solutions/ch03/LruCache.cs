namespace DotNetMastery.Chapter03;

public sealed class LruCache<TKey, TValue> where TKey : notnull
{
    private readonly int _capacity;
    private readonly Dictionary<TKey, Node> _nodes;
    private Node? _head;
    private Node? _tail;

    public LruCache(int capacity)
    {
        if (capacity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        _capacity = capacity;
        _nodes = new Dictionary<TKey, Node>(capacity);
    }

    public int Capacity => _capacity;

    public int Count => _nodes.Count;

    public void Set(TKey key, TValue value)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (_nodes.TryGetValue(key, out Node? existing))
        {
            existing.Value = value;
            MoveToFront(existing);
            return;
        }

        if (_nodes.Count == _capacity)
        {
            RemoveTail();
        }

        var node = new Node(key, value);
        _nodes.Add(key, node);
        AddFront(node);
    }

    public bool TryGet(TKey key, out TValue value)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        if (!_nodes.TryGetValue(key, out Node? node))
        {
            value = default!;
            return false;
        }

        MoveToFront(node);
        value = node.Value;
        return true;
    }

    public bool Contains(TKey key)
    {
        if (key is null)
        {
            throw new ArgumentNullException(nameof(key));
        }

        // Lookup only. Recency changes on Set and TryGet.
        return _nodes.ContainsKey(key);
    }

    private void RemoveTail()
    {
        Node removed = _tail!;
        Unlink(removed);
        _nodes.Remove(removed.Key);
    }

    private void MoveToFront(Node node)
    {
        if (ReferenceEquals(_head, node))
        {
            return;
        }

        Unlink(node);
        AddFront(node);
    }

    private void AddFront(Node node)
    {
        node.Previous = null;
        node.Next = _head;
        if (_head is not null)
        {
            _head.Previous = node;
        }
        else
        {
            _tail = node;
        }

        _head = node;
    }

    private void Unlink(Node node)
    {
        if (node.Previous is not null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            _head = node.Next;
        }

        if (node.Next is not null)
        {
            node.Next.Previous = node.Previous;
        }
        else
        {
            _tail = node.Previous;
        }

        node.Previous = null;
        node.Next = null;
    }

    private sealed class Node
    {
        public Node(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public TKey Key { get; }

        public TValue Value { get; set; }

        public Node? Previous { get; set; }

        public Node? Next { get; set; }
    }
}
