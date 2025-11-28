using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Entities;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Students;

public class AddStudentRequest(
    decimal gradeLevel,
    int studentNumber,
    string firstName,
    string lastName) : IRequest<Response<BaseResponse>>
{
    public AddStudentRequest() : this(-1, -1,
        string.Empty, string.Empty)
    {
    }

    public decimal GradeLevel { get; set; } = gradeLevel;
    public int StudentNumber { get; set; } = studentNumber;
    public string FirstName { get; set; } = firstName;
    public string LastName { get; set; } = lastName;


    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel =>
        new[] { FirstName, LastName }.Any(string.IsNullOrEmpty)
        || GradeLevel == -1 || StudentNumber == -1;

    public Student ToStudent()
        => new Student
        {
            Id = 0,
            StudentNumber = StudentNumber,
            FirstName = FirstName,
            LastName = LastName,
            GradeLevel = GradeLevel
        };
}