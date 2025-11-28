namespace ExamProgram.Domain.Models.DTOs.FilterResults;

public sealed record FilteredStudentDto(
    int Id,
    int StudentNumber,
    decimal GradeLevel,
    string FirstName,
    string LastName);