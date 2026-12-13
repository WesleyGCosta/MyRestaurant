using Application.Interface;
using Application.Interface.Queries;
using Domain.Entities;
using Domain.Interfaces;
using Infra.Contexts;
using Infra.Gateways.MercadoPago;
using Infra.Persistences;
using Infra.Queries;
using Infra.Seeds;
using Infra.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System.Net.Http.Headers;

namespace Infra
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfra(this IServiceCollection services)
        {
            services.AddScoped<ICashSessionRepository, CashSessionRepository>();
            services.AddScoped<ITableRepository, TableRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IProductQuery, ProductQuery>();

            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped<IIdentityTransactionManager, IdentityTransactionManager>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IdentitySeeder>();

            services.AddHttpClient<IPixGateway, MercadoPagoPixGatewayAdapter>((provider, client) =>
            {
                var settings = provider.GetRequiredService<IOptions<MercadoPagoSettings>>().Value;

                client.BaseAddress = new Uri(settings.BaseUrl);
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", settings.AccessToken);
                client.Timeout = TimeSpan.FromSeconds(10);
            });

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
