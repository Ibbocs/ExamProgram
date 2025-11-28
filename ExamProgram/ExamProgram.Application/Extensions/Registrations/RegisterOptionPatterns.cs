using ExamProgram.Domain.Models.Configs;
using Microsoft.Extensions.DependencyInjection;

namespace ExamProgram.Application.Extensions.Registrations;

public static class RegisterOptionPatterns
{
    public static void AddAllOption(this IServiceCollection services, ExamProgramConfigs configuration)
    {
        // services.Configure<TokenCredentials>(option =>
        // {
        //     option.AccessTokenExpiration = configuration.Token.AccessTokenExpiration;
        //     option.Audience = configuration.Token.Audience;
        //     option.Issuer = configuration.Token.Issuer;
        //     option.RefreshExpiration = configuration.Token.RefreshExpiration;
        //     option.SecurityKey = configuration.Token.SecurityKey;
        //     option.RefreshTokenSecret = configuration.Token.RefreshTokenSecret;
        // });
    }
}