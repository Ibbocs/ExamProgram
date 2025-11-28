namespace ExamProgram.Domain.Models.Entities;

public class Lesson(
    int id,
    string lessonCode,
    string lessonName,
    decimal gradeLevel,
    string teacherFirstName,
    string teacherLastName)
{
    public Lesson() : this(-1, string.Empty, string.Empty, -1,
        string.Empty, string.Empty)
    {
    }

    public int Id { get; set; } = id;
    public string LessonCode { get; set; } = lessonCode;
    public string LessonName { get; set; } = lessonName;
    public decimal GradeLevel { get; set; } = gradeLevel;
    public string TeacherFirstName { get; set; } = teacherFirstName;
    public string TeacherLastName { get; set; } = teacherLastName;
}