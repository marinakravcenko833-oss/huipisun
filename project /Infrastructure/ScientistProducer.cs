using project.Application.Interfaces;
using project.Domain.Entities;
using project.Domain.Enums;

namespace project.Infrastructure;

public class ScientistProducer : IProducer<Scientist>
{                 
    public Scientist Produce()
    {
        string name = Console.ReadLine();
        if (name == null || name == "")
        {
            throw new InvalidOperationException();
        }

        if (!int.TryParse(Console.ReadLine(), out int choose))
        {
            throw new InvalidOperationException("enter integer");
        }

        FieldType field;
        switch (choose)
        {
            case 0:
                field = FieldType.Physics;
                break;
            case 1:
                field = FieldType.Mathematics;
                break;
            case 2:
                field = FieldType.Biology;
                break;
            case 3:
                field = FieldType.ComputerScience;
                break;

            default:
                throw new InvalidCastException("uncorrect data");
        }

        return new Scientist(name, field);
    }
}