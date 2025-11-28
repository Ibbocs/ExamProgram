using ExamProgram.Application.Extensions.Validators;
using ExamProgram.Application.Utilities.BaseLogics.Rules;
using ExamProgram.Domain.Models.Configs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Registrations;

public static class MainExtension
{
    public static void AddMainExtension(this IServiceCollection services, IConfiguration config,
        ExamProgramConfigs configuration)
    {
        services.AddEfCore(configuration);
        services.AddFluentValidation();
        services.AddMediatr();
        services.AddCqrsRules(typeof(BaseRule).Assembly);
        services.AddServices();
        services.AddLogging();
        services.AddAllOption(configuration);
        services.UseCustomValidatorResponse();
    }
}