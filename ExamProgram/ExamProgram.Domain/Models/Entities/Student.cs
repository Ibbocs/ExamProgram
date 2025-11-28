namespace ExamProgram.Domain.Models.Entities;

public class Student(int id, int studentNumber, string firstName, string lastName, decimal gradeLevel)
{
    public Student() : this(-1, -1, string.Empty, string.Empty, -1)
    {
    }

    public int Id { get; set; } = id;
    public int StudentNumber { get; set; } = studentNumber;
    public string FirstName { get; set; } = firstName;
    public string LastName { get; set; } = lastName;
    public decimal GradeLevel { get; set; } = gradeLevel;
}