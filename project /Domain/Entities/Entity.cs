namespace project.Domain.Entities;

public abstract class Entity
{
    public Guid Id { get; }
    public Entity ()
    {
        Id = new Guid();
    }
}