using System.Collections.Concurrent;

namespace LunaBot.Bridge.Tools;

public class DataQueue<T, TKey> : IDataQueue<T, TKey> where T : new() {
    private ConcurrentDictionary<TKey, T> _pendingData;

    public DataQueue() {
        _pendingData = new();
    }

    public Task EnqueueOrUpdateAsync(T data, TKey key) {
        _pendingData.AddOrUpdate(key, data, (key, oldData) => data);
        return Task.CompletedTask;
    }

    public Task<List<T>> DequeueBatchAsync(int batchSize) {
        List<T> batch = new();
        IEnumerator<KeyValuePair<TKey, T>> enumerator = _pendingData.GetEnumerator();

        while(batch.Count < batchSize && enumerator.MoveNext())
            if (_pendingData.TryRemove(enumerator.Current.Key, out T item))
                batch.Add(item);

        return Task.FromResult(batch);
    }

    public async Task FlushAsync(TKey key, IDataBase<T> db) {
        if (_pendingData.TryRemove(key, out T data))
            await db.InsertOrReplaceAsync(data);
    }
}