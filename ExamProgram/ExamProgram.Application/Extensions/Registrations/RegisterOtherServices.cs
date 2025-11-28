using ExamProgram.Application.Utilities.Validators.Lessons;
using ExamProgram.Domain.Models.Configs;
using ExamProgram.MsSql.DbContexts;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Registrations;

public static class RegisterOtherServices
{
    public static void AddEfCore(this IServiceCollection services, ExamProgramConfigs configuration)
    {
        services.AddDbContext<ExamProgramDbContext>(options =>
        {
            options.UseSqlServer(configuration.Database.ToString());
        });
    }

    public static void AddFluentValidation(this IServiceCollection services)
    {
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<AddLessonRequestValidator>();
    }
}