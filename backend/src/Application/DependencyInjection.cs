using Application.Interface;
using Application.Services;
using Domain.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAplication(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            services.AddScoped<ICashSessionService, CashSessionService>();
            services.AddScoped<ITableService, TableService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IPixChargeService, PixChargeService>();


            services.AddScoped<IPaymentService, PaymentService>();


            services.AddScoped<IPaymentStrategy, CashPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, PixPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, CreditCardPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, DebitCardPaymentStrategy>();

            return services;
        }
    }
}
