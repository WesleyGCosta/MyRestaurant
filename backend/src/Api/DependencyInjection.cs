using Api.Helpers;
using Api.Identity;
using Application.Interface;
using Application.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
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

        public static IServiceCollection AddAuthApi(this IServiceCollection services)
        {
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((options, jwt) =>
                {
                    options.TokenValidationParameters = JwtHelpers.GetTokenValidationParameters(jwt.Value);
                });

            services.AddAuthorization();
            return services;
        }

        public static IServiceCollection AddApi(this IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, CurrentUser>();

            services.AddAuthApi();
            services.AddConfigProblemDetails();
            return services;
        }

    }
}
