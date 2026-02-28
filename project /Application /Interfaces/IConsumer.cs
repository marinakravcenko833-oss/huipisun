namespace project.Application.Interfaces;

public interface IConsumer<in T>
{
    void Consume(T item);
}