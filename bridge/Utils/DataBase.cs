using SQLite;
using System.Linq.Expressions;

namespace LunaBot.Bridge.Tools;

public class DataBase<T> : IDataBase<T> where T : new() {
    private SQLiteAsyncConnection _db;

    public DataBase(string path) {
        _db = new SQLiteAsyncConnection(path);
        _db.CreateTableAsync<T>().Wait();
    }

    public async Task<List<T>> GetAllAsync() => await _db.Table<T>().ToListAsync();
    public async Task<List<T>> GetManyAsync(Expression<Func<T, bool>> predicate) => await _db.Table<T>().Where(predicate).ToListAsync();
    public async Task<T> GetAsync(object key) => await _db.FindAsync<T>(key);
    public async Task InsertOrReplaceAsync(T data) => await _db.InsertOrReplaceAsync(data);
    public async Task InsertOrReplaceAllAsync(IEnumerable<T> data) => await _db.RunInTransactionAsync(tran => {
        foreach (T item in data)
            tran.InsertOrReplace(item);
    });
    public async Task UpdateAsync(T data) => await _db.UpdateAsync(data);
    public async Task UpdateAllAsync(IEnumerable<T> data) => await _db.RunInTransactionAsync(tran => {
        foreach(T item in data)
            tran.Update(item);
    });
    public async Task DeleteAsync(T data) => await _db.DeleteAsync(data);
    public async Task DeleteAllAsync(IEnumerable<T> data) => await _db.RunInTransactionAsync(tran => {
        foreach(T item in data)
            tran.Delete(item);
    });
}