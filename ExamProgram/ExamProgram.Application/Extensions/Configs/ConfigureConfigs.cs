using ExamProgram.Domain.Models.Configs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Configs;

public static class ConfigureConfigs
{
    public static ExamProgramConfigs ConfigureConfig(this IServiceCollection services,
        IConfiguration configuration)
    {
        var configs = configuration.GetSection("Configs").Get<ExamProgramConfigs>()
                      ?? new ExamProgramConfigs();
        services.AddSingleton(configs);
        return configs;
    }
}