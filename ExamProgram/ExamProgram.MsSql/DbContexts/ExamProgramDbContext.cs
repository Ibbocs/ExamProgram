using ExamProgram.Domain.Configurations.Entities;
using ExamProgram.Domain.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace ExamProgram.MsSql.DbContexts;

public class ExamProgramDbContext : DbContext
{
    public DbSet<Lesson> Lessons { get; set; }
    public DbSet<Exam> Exams { get; set; }
    public DbSet<Student> Students { get; set; }

    public ExamProgramDbContext(DbContextOptions<ExamProgramDbContext> options) : base(options)
    {
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        //builder.UseSnakeCaseNamingConvention();

        builder.ApplyConfigurationsFromAssembly(typeof(ExamEntityTypeConfiguration).Assembly);
        // builder.ApplyConfiguration(new ExamEntityTypeConfiguration());
        // builder.ApplyConfiguration(new AppUserConfiguration());
    }
}