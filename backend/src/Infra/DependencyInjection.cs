using Application.Interface;
using Application.Interface.Queries;
using Domain.Entities;
using Domain.Interfaces;
using Infra.Contexts;
using Infra.Persistences;
using Infra.Queries;
using Infra.Seeds;
using Microsoft.AspNetCore.Identity;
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
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductQuery, ProdutoQuery>();

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IIdentityTransactionManager, IdentityTransactionManager>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IdentitySeeder>();

            return services;
        }


        public static IServiceCollection AddDbContexts(this IServiceCollection services, string? connectionString)
        {

            services.AddDbContext<IdentityContext>(options =>
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention());

            services.AddDbContext<DataContext>(options =>
                options
                    .UseNpgsql(connectionString)
                    .UseSnakeCaseNamingConvention());
            return services;
        }

        public static IServiceCollection AddConfigIdentityCore(this IServiceCollection services)
        {
            services.AddIdentityCore<User>()
                .AddRoles<Role>()
                .AddEntityFrameworkStores<IdentityContext>();

            return services;
        }

    }
}
