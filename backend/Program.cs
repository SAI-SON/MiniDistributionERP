using System.Text.Json.Serialization;
using DistributionERP.Data;
using DistributionERP.Data.Seed;
using DistributionERP.Extensions;
using DistributionERP.Middleware;
using DistributionERP.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =====================================
// Database Connection
// =====================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// =====================================
// Controllers and JSON Configuration
// =====================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(
                allowIntegerValues: false));
    });

// =====================================
// Request Validation
// =====================================

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory =
        ValidationResponseFactory.Create;
});

// =====================================
// Dependency Injection
// =====================================

builder.Services.AddApplicationServices();

// =====================================
// JWT Authentication
// =====================================

builder.Services.AddJwtAuthentication(
    builder.Configuration);

// =====================================
// CORS Configuration
// =====================================

builder.Services.AddFrontendCors(
    builder.Configuration);

// =====================================
// Swagger Documentation
// =====================================

builder.Services.AddSwaggerDocumentation();

// =====================================
// Build Application
// =====================================

var app = builder.Build();

// Global Exception Handling

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger

app.UseSwaggerDocumentation();

// HTTPS

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Routing

app.UseRouting();

// CORS

app.UseCors(CorsExtensions.FrontendPolicy);

// Authentication and Authorization

app.UseAuthentication();

app.UseAuthorization();

// API Controllers

app.MapControllers();

// =====================================
// Database Seeding
// =====================================

if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("Seed:Enabled"))
{
    await DatabaseSeeder.SeedAsync(
        app.Services,
        app.Lifetime.ApplicationStopping);
}

// =====================================
// Start Application
// =====================================

app.Run();
