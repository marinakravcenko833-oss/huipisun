using project.Domain.Enums;

namespace project.Domain.Entities;

public class Scientist : Person
{
    public FieldType FieldType { get; }
    public Scientist(string name, FieldType field) : base(name)
    {
        FieldType = field; 
    }
}