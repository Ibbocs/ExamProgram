using ExamProgram.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamProgram.Domain.Configurations.Entities;

public class ExamEntityTypeConfiguration : IEntityTypeConfiguration<Exam>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.ToTable("exams");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.LessonId)
            .HasColumnName("lesson_id")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.StudentId)
            .HasColumnName("student_id")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(x => x.ExamDate)
            .HasColumnName("exam_date")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(x => x.Score)
            .HasColumnName("score")
            .HasColumnType("numeric(1)")
            .IsRequired();
        
        builder.HasOne(x => x.Lesson)
            .WithMany()
            .HasForeignKey(x => x.LessonId)
            .HasConstraintName("FK_Exams_Lessons");

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .HasConstraintName("FK_Exams_Students");
    }
}