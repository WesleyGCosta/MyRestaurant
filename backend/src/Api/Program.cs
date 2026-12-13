using Api;
using Application;
using Application.Settings;
using Infra;
using Infra.Contexts;
using Infra.Seeds;
using Infra.Settings;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddOptions<JwtSettings>().Bind(builder.Configuration.GetSection(JwtSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<MercadoPagoSettings>().Bind(builder.Configuration.GetSection(MercadoPagoSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<AdminSeedSettings>().Bind(builder.Configuration.GetSection(AdminSeedSettings.SectionName)).ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddDbContexts(builder.Configuration.GetConnectionString("DefaultConnection")).AddConfigIdentityCore();

builder.Services.AddAplication();
builder.Services.AddInfra();
builder.Services.AddApi();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("Angular", policy => policy
        .WithOrigins(builder.Configuration.GetSection("CORS:ORIGIN").Get<string>()!)
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    using var scope = app.Services.CreateScope();
    var dataContext = scope.ServiceProvider.GetRequiredService<DataContext>();
    var identityContext = scope.ServiceProvider.GetRequiredService<IdentityContext>();

    dataContext.Database.Migrate();
    identityContext.Database.Migrate();
    await scope.ServiceProvider.GetRequiredService<IdentitySeeder>().SeedAsync();


}
app.UseExceptionHandler();

app.UseHttpsRedirection();
app.UseCors("Angular");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();