using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Entities;
using MediatR;
using Microsoft.IdentityModel.Tokens;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Exams;

public class UpdateExamRequest(
    int studentNumber,
    string lessonCode,
    DateTime examDate,
    decimal score,
    int id) : IRequest<Response<BaseResponse>>
{
    public UpdateExamRequest() : this(-1, string.Empty, DateTime.MinValue, -1, -1)
    {
    }

    public int Id { get; set; } = id;
    public int StudentNumber { get; set; } = studentNumber;
    public string LessonCode { get; set; } = lessonCode;

    public DateTime ExamDate { get; set; } = examDate;
    public decimal Score { get; set; } = score;

    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel =>
        LessonCode.IsNullOrEmpty() || ExamDate == DateTime.MinValue
                                   || StudentNumber == -1 || Score == -1 || Id == -1;

    public Exam ToExam(Exam exam, int lessonId, int studentId)
    {
        exam.Id = Id;
        exam.LessonId = lessonId;
        exam.StudentId = studentId;
        exam.Score = Score;
        exam.ExamDate = ExamDate;
        return exam;
    }
}