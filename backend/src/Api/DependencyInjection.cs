using Api.Helpers;
using Aplication.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace Api
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddConfigProblemDetails(this IServiceCollection services)
        {
            services.AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = context =>
                {
                    if (context.ProblemDetails.Title == "One or more validation errors occurred.")
                    {
                        context.ProblemDetails.Title = "Um ou mais erros de validação ocorreram.";
                    }
                };
            });
            return services;
        }

        public static IServiceCollection AddAuthApi(this IServiceCollection services, JwtSettings? jwtSettings)
        {
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = JwtHelpers.GetTokenValidationParameters(jwtSettings!);
            });

            services.AddAuthorization();
            return services;
        }
    }
}
