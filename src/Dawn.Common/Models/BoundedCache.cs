namespace Dawn.Common.Models;

public sealed class BoundedCache<TKey, TValue>(int limit) where TKey : notnull
{
    private readonly Lock _gate = new();
    private readonly Dictionary<TKey, TValue> _items = [];
    private readonly Queue<TKey> _insertionOrder = new();

    public bool TryGetValue(TKey key, out TValue value)
    {
        using (_gate.EnterScope())
            return _items.TryGetValue(key, out value!);

    }

    public TValue GetOrAdd(TKey key, Func<TKey, TValue> create)
    {
        using (_gate.EnterScope())
        {
            if (_items.TryGetValue(key, out var existing))
                return existing;

            var value = create(key);
            _items.Add(key, value);
            _insertionOrder.Enqueue(key);

            while (_items.Count > limit)
                _items.Remove(_insertionOrder.Dequeue());

            return value;
        }
    }

    public int Count
    {
        get
        {
            using (_gate.EnterScope())
                return _items.Count;
        }
    }

    public bool ContainsKey(TKey key)
    {
        using (_gate.EnterScope())
            return _items.ContainsKey(key);
    }
}
