using Microsoft.VisualBasic.FileIO;

namespace project.Domain.Entities;

public class ScientistProfile : Entity
{
    public string Name { get; }   
    public FieldType FieldType { get; }
    public ScientistProfile (string name, FieldType field)
    {
        Name = name;
        FieldType = field;
    }

    public ScientistProfile ()
    {

    }
}