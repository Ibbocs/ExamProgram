namespace ExamProgram.Domain.Models.Entities;

public class Exam(int id, int lessonId, int studentId, DateTime examDate, decimal score)
{
    public Exam() : this(-1, -1, -1, DateTime.MinValue, -1)
    {
    }

    public int Id { get; set; } = id;
    public int LessonId { get; set; } = lessonId;
    public int StudentId { get; set; } = studentId;
    public DateTime ExamDate { get; set; } = examDate;
    public decimal Score { get; set; } = score;

    public virtual Lesson Lesson { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}