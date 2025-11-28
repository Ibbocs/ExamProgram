using System.Text.Json.Serialization;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Domain.Models.Bases;
using ExamProgram.Domain.Models.Entities;
using MediatR;

namespace ExamProgram.Application.Implementations.Patterns.CQRS.Requests.Commands.Lessons;

public class UpdateLessonRequest(
    string lessonCode,
    string lessonName,
    decimal gradeLevel,
    string teacherFirstName,
    string teacherLastName,
    int id) : IRequest<Response<BaseResponse>>
{
    public UpdateLessonRequest() : this(string.Empty, string.Empty, -1, string.Empty,
        string.Empty, -1)
    {
    }

    public int Id { get; set; } = id;
    public string LessonCode { get; set; } = lessonCode;
    public string LessonName { get; set; } = lessonName;
    public decimal GradeLevel { get; set; } = gradeLevel;
    public string TeacherFirstName { get; set; } = teacherFirstName;
    public string TeacherLastName { get; set; } = teacherLastName;

    [JsonIgnore]
    [Newtonsoft.Json.JsonIgnore]
    public bool CheckEmptyModel =>
        new[] { LessonCode, LessonName, TeacherFirstName, TeacherLastName }.Any(string.IsNullOrEmpty)
        || GradeLevel == -1 || Id == -1;

    public Lesson ToLesson(Lesson lesson)
    {
        lesson.Id = Id;
        lesson.LessonCode = LessonCode;
        lesson.LessonName = LessonName;
        lesson.GradeLevel = GradeLevel;
        lesson.TeacherFirstName = TeacherFirstName;
        lesson.TeacherLastName = TeacherLastName;
        return lesson;
    }
}