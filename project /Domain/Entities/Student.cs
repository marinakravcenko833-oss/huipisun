namespace project.Domain.Entities;

public class Student : Person
{
    public string NameOfUniversity { get; }
    public Student(string name, string university) : base(name)
    {
        NameOfUniversity = university;   
    }
}