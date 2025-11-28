using ExamProgram.Domain.Models.Constants.Databases;
using ExamProgram.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamProgram.Domain.Configurations.Entities;

public class LessonEntityTypeConfiguration : IEntityTypeConfiguration<Lesson>
{
    public void Configure(EntityTypeBuilder<Lesson> builder)
    {
        builder.ToTable("lessons");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.LessonCode)
            .HasColumnName("lesson_code")
            .HasColumnType("char(3)")
            .IsRequired();

        builder.HasIndex(x => x.LessonCode)
            .HasDatabaseName(UniqueKeyNames.LessonCode)
            .IsUnique();

        builder.Property(x => x.LessonName)
            .HasColumnName("lesson_name")
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.GradeLevel)
            .HasColumnName("grade_level")
            .HasColumnType("numeric(2)")
            .IsRequired();

        builder.Property(x => x.TeacherFirstName)
            .HasColumnName("teacher_first_name")
            .HasColumnType("varchar(20)")
            .IsRequired();

        builder.Property(x => x.TeacherLastName)
            .HasColumnName("teacher_last_name")
            .HasColumnType("varchar(20)")
            .IsRequired();
    }
}