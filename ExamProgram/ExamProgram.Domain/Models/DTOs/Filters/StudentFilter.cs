namespace ExamProgram.Domain.Models.DTOs.Filters;

public sealed record StudentFilter(
    int? Id = null,
    int? StudentNumber = null,
    string? FirstName = null,
    string? LastName = null,
    decimal? GradeLevel = null);