using ExamProgram.MsSql.Implementations.UnitOfWorks;
using ExamProgram.Repository.Abstractions;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Registrations;

public static class ServiceRegistration
{
    public static void AddServices(this IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddHttpContextAccessor();
    }
}