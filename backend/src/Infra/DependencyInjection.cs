using Aplication.Interface;
using Domain.Interfaces;
using Infra.Contexts;
using Infra.Persistences;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infra
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services)
        {
            services.AddScoped<ICashSessionRepository, CashSessionRepository>();
            services.AddScoped<ITableRepository, TableRepository>();

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
           
            return services;
        }


        public static IServiceCollection AddDbContext(this IServiceCollection services, string? connectionString)
        {
            services.AddDbContext<DataContext>(options =>
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention());
            return services;
        }
    }
}
