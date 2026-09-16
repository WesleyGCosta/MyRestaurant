using Api.Endpoints;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<DataContext>(
    options => options
                .UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
                .UseSnakeCaseNamingConvention());

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    using var scope = app.Services.CreateScope();

    var context = scope.ServiceProvider
        .GetRequiredService<DataContext>();

    context.Database.Migrate();

}

app.UseHttpsRedirection();

var api = app.MapGroup("/api");
api.MapCashSessionEndpoints();

app.Run();