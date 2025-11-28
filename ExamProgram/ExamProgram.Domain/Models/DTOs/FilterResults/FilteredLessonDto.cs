namespace ExamProgram.Domain.Models.DTOs.FilterResults;

public sealed record FilteredLessonDto(
    int Id,
    string LessonCode,
    string LessonName,
    decimal GradeLevel,
    string TeacherFirstName,
    string TeacherLastName);