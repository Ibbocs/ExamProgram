namespace ExamProgram.Domain.Models.DTOs.Filters;

public sealed record ExamFilter(
    int? Id = null,
    int? LessonId = null,
    int? StudentId = null,
    DateTime? ExamDate = null,
    decimal? Score = null,
    int? StudentNumber = null,
    string? LessonCode = null);