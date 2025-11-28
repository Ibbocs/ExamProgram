using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Entities;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;

public class UpdateStudentRequest(
    decimal gradeLevel,
    int studentNumber,
    string firstName,
    string lastName,
    int id) : IRequest<Response<BaseResponse>>
{
    public UpdateStudentRequest() : this(-1, -1, string.Empty,
        string.Empty, -1)
    {
    }

    public int Id { get; set; } = id;
    public decimal GradeLevel { get; set; } = gradeLevel;
    public int StudentNumber { get; set; } = studentNumber;
    public string FirstName { get; set; } = firstName;
    public string LastName { get; set; } = lastName;

    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel =>
        new[] { FirstName, LastName }.Any(string.IsNullOrEmpty)
        || GradeLevel == -1 || Id == -1 || StudentNumber == -1;

    public Student ToStudent(Student student)
    {
        student.Id = Id;
        student.GradeLevel = GradeLevel;
        student.StudentNumber = StudentNumber;
        student.FirstName = FirstName;
        student.LastName = LastName;
        return student;
    }
}