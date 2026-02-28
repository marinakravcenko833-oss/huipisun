namespace project.Infrastructure.Caching;

public class KeyedCache<TKey, TValue> where TKey : notnull where TValue : class
{
    private Dictionary<TKey, TValue> collection = new Dictionary<TKey, TValue>();
    public void Set(TKey key, TValue value)
    {
        collection.Add(key, value);   
    }   
    
    public bool TryGet(TKey key, out TValue? value)
    {
        return collection.TryGetValue(key, out value);
    }

    public bool Remove(TKey key)
    {
        return collection.Remove(key);
    }
}