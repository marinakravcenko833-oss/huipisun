namespace project.Application.Interfaces;

public interface IProducer<out T>
{
    T Produce();
}