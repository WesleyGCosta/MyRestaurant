using Api;
using Api.Endpoints;
using Aplication;
using Aplication.Settings;
using Infra;
using Infra.Contexts;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection(JwtSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddDbContexts(builder.Configuration.GetConnectionString("DefaultConnection")).AddConfigIdentityCore();
builder.Services.AddAplication();
builder.Services.AddInfra();
builder.Services.AddAuthApi(builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>());
builder.Services.AddConfigProblemDetails();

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

app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
api.MapAuthEndpoints();
api.MapCashSessionEndpoints();
api.MapTableEndpoints();


await app.RunAsync();