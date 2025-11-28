using System.Reflection;
using ExamProgram.Application.Implementations.Patterns.CQRS.Responses;
using ExamProgram.Application.Utilities.BaseLogics.Rules;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Registrations;

public static class CqrsServices
{
    public static void AddMediatr(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(BaseResponse).Assembly));
    }

    public static void AddCqrsRules(this IServiceCollection services, Assembly assembly)
    {
        services.AddRulesFromAssemblyContaining(assembly, typeof(BaseRule));
    }

    private static IServiceCollection AddRulesFromAssemblyContaining(this IServiceCollection services,
        Assembly assembly, Type type)
    {
        var types = assembly.GetTypes().Where(t => t.IsSubclassOf(type) && type != t).ToList();
        foreach (var item in types)
            services.AddTransient(item);

        return services;
    }
}