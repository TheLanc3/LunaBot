namespace LunaBot.Bridge.Tools;

public interface IDataQueue<T, TKey> where T : new() {
    Task EnqueueOrUpdateAsync(T data, TKey key);
    Task<List<T>> DequeueBatchAsync(int batchSize);
    Task FlushAsync(TKey key, IDataBase<T> db);
}