using project.Application.Interfaces.Repositories;
using project.Domain.Entities;

namespace project.Infrastructure;

public class InMemoryRepository<T> : IRepository<T> where T : Entity, new()
{
    private Dictionary<Guid, T> collection = new Dictionary<Guid, T>();

    public void Add(T entity)
    {
        if (entity == null)
            throw new ArgumentNullException("entity is null");

        collection.Add(entity.Id, entity);
    }

    public T Create()
    {
        T entity = new T();
        Add(entity);
        return entity;
    }

    public T? Get(Guid id)
    {
        collection.TryGetValue(id, out T entity);
        return entity;
    }

    public IReadOnlyList<T> GetAll()
    {
        return collection.Values.ToList();
    }
}