using Api.Endpoints;
using Infra.Contexts;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Infra;
using Aplication;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext(builder.Configuration.GetConnectionString("DefaultConnection"));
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

    var context = scope.ServiceProvider
        .GetRequiredService<DataContext>();

    context.Database.Migrate();

}

app.UseHttpsRedirection();

var api = app.MapGroup("/api");
api.MapCashSessionEndpoints();
api.MapTableEndpoints();

await app.RunAsync();