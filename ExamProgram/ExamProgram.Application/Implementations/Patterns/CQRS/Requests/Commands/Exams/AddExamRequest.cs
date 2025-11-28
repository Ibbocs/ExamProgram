using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Entities;
using MediatR;
using Microsoft.IdentityModel.Tokens;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;

public class AddExamRequest(
    int studentNumber,
    string lessonCode,
    DateTime examDate,
    decimal score) : IRequest<Response<BaseResponse>>
{
    public AddExamRequest() : this(-1, string.Empty, DateTime.MinValue, -1)
    {
    }

    public int StudentNumber { get; set; } = studentNumber;
    public string LessonCode { get; set; } = lessonCode;

    public DateTime ExamDate { get; set; } = examDate;
    public decimal Score { get; set; } = score;


    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel =>
        LessonCode.IsNullOrEmpty() || ExamDate == DateTime.MinValue
                                   || StudentNumber == -1 || Score == -1;

    public Exam ToExam(int lessonId, int studentId)
        => new Exam
        {
            Id = 0,
            LessonId = lessonId,
            StudentId = studentId,
            ExamDate = ExamDate,
            Score = Score
        };
}