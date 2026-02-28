using project.Application.Interfaces;
using project.Domain.Entities;

namespace project.Infrastructure;

public class PersonLogger : IConsumer<Person>
{
    public void Consume(Person item)
    {
        Console.WriteLine($"{item.Name} was joined!");   
    }
}