namespace ExamProgram.Domain.Models.DTOs.FilterResults;

public sealed record FilteredExamDto(
    int Id,
    int LessonId,
    int StudentId,
    DateTime ExamDate,
    decimal Score,
    FilteredLessonDto LessonDto,
    FilteredStudentDto StudentDto);