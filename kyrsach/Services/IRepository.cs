using Kyrsach.Models;

namespace Kyrsach.Services;

/// <summary>Defines basic operations for storing entities.</summary>
public interface IRepository<T> where T : WorkItem
{
    IReadOnlyList<T> GetAll();

    T? GetById(Guid id);

    void Add(T item);

    bool Update(T item);

    bool Delete(Guid id);
}
