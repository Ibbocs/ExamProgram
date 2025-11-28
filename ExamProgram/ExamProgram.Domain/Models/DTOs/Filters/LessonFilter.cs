namespace ExamProgram.Domain.Models.DTOs.Filters;

public sealed record LessonFilter(
    int? Id = null,
    string? LessonCode = null,
    string? LessonName = null,
    decimal? GradeLevel = null,
    string? TeacherFirstName = null,
    string? TeacherLastName = null);