using Api.Endpoints;
using Aplication;
using Aplication.Settings;
using Infra;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection(JwtSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddDbContexts(builder.Configuration.GetConnectionString("DefaultConnection")).AddConfigIdentityCore();
builder.Services.AddAplication();
builder.Services.AddInfra();

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        if (context.ProblemDetails.Title == "One or more validation errors occurred.")
        {
            context.ProblemDetails.Title = "Um ou mais erros de validação ocorreram.";
        }
    };
});

builder.Services.AddValidation();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    using var scope = app.Services.CreateScope();

    scope.ServiceProvider.GetRequiredService<DataContext>().Database.Migrate();
    scope.ServiceProvider.GetRequiredService<IdentityContext>().Database.Migrate();

}

app.UseHttpsRedirection();

var api = app.MapGroup("/api");
api.MapAuthEndpoints();
api.MapCashSessionEndpoints();
api.MapTableEndpoints();


await app.RunAsync();