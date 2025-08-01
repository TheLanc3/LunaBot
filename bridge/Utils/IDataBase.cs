using System.Linq.Expressions;

namespace LunaBot.Bridge.Tools;

public interface IDataBase<T> where T : new() {
    Task<List<T>> GetAllAsync();
    Task<List<T>> GetManyAsync(Expression<Func<T, bool>> predicate);
    Task<T> GetAsync(object key);
    Task InsertOrReplaceAsync(T data);
    Task InsertOrReplaceAllAsync(IEnumerable<T> data);
    Task UpdateAsync(T data);
    Task UpdateAllAsync(IEnumerable<T> data);
    Task DeleteAsync(T data);
    Task DeleteAllAsync(IEnumerable<T> data);
}