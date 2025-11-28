using ExamProgram.Domain.Models.Constants.Databases;
using ExamProgram.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamProgram.Domain.Configurations.Entities;

public class StudentEntityTypeConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("students");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(x => x.StudentNumber)
            .HasColumnName("student_number")
            .HasColumnType("int")
            .IsRequired();

        builder.HasIndex(x => x.StudentNumber)
            .HasDatabaseName(UniqueKeyNames.StudentNumber)
            .IsUnique();

        builder.Property(x => x.FirstName)
            .HasColumnName("first_name")
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasColumnName("last_name")
            .HasColumnType("varchar(30)")
            .IsRequired();

        builder.Property(x => x.GradeLevel)
            .HasColumnName("grade_level")
            .HasColumnType("numeric(2)")
            .IsRequired();
    }
}