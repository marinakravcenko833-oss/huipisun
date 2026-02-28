using project.Application.Interfaces.Mapping;
using project.Domain.Entities;

namespace project.Infrastructure.Mapping;

public class ScientistToPersonMapper : IMapper<Scientist, Person>
{
    public Person Map(Scientist input)
    {
        if (input == null)
            throw new ArgumentNullException();

        return input;
    }
}