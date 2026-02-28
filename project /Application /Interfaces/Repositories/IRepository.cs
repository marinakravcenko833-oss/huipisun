using project.Domain.Entities;

namespace project.Application.Interfaces.Repositories;

public interface IRepository<T> where T : Entity, new()
{
    T Create();
    void Add(T entity);
    T? Get(Guid id);
    IReadOnlyList<T> GetAll();
}