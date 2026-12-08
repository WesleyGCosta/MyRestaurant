using Aplication.Interface;
using Aplication.Interface.Queries;
using Aplication.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Aplication
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<ICashSessionService, CashSessionService>();
            services.AddScoped<ITableService, TableService>();
            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}
