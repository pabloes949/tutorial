namespace Linq;

public class Student
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public DateTime BirthDate { get; set; }
    public string Index { get; set; }
    public double[] Grades { get; set; }
    public int Field { get; set; }
    
    public Student(string name, string surname, DateTime birthDate, string index, int field, double[] grades)
    {
        this.Name = name;
        this.Surname = surname;
        this.BirthDate = birthDate;
        this.Index = index;
        this.Grades = grades;
        this.Field = field;
    }

    public override string ToString()
    {
        return String.Format("[Student]: {0} {1} [{2}]", Name, Surname, Index);
    }
}

public class Field
{
    public string Name { get; }
    public int Id { get; }

    public Field(string name, int id)
    {
        this.Name = name;
        this.Id = id;
    }
}