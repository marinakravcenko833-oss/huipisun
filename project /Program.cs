using project.Application.Interfaces;
using project.Application.Interfaces.Mapping;
using project.Application.Interfaces.Repositories;
using project.Domain.Entities;
using project.Infrastructure;
using project.Infrastructure.Caching;
using project.Infrastructure.Mapping;

namespace project;

class Program
{
    static void Main(string[] args)
    {
        IRepository<ScientistProfile> repository = new InMemoryRepository<ScientistProfile>();
        IConsumer<Person> consumer = new PersonLogger();
        IProducer<Scientist> producer = new ScientistProducer();
        IMapper<Scientist, Person> mapper = new ScientistToPersonMapper();

        Scientist scientist1 = producer.Produce();
        consumer.Consume(scientist1);

        Person person = mapper.Map(scientist1); 

        ScientistProfile scientisticProfile = repository.Create();
        ScientistProfile? scientisticById = repository.Get(scientisticProfile.Id);
        IReadOnlyList<ScientistProfile> scientisticList = repository.GetAll();

        KeyedCache<Guid, ScientistProfile> cache = new KeyedCache<Guid, ScientistProfile>();
        cache.Set(scientisticProfile.Id, scientisticProfile);
        Console.WriteLine(cache.TryGet(scientisticProfile.Id, out scientisticProfile));

        Console.WriteLine(cache.Remove(scientisticProfile.Id));
        Console.WriteLine(cache.TryGet(scientisticProfile.Id, out scientisticProfile));
    }
}