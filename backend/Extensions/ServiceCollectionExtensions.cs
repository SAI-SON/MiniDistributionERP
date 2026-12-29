using DistributionERP.Helpers;
using DistributionERP.Interfaces;
using DistributionERP.Models;
using DistributionERP.Services;
using Microsoft.AspNetCore.Identity;

namespace DistributionERP.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        // Authentication
        services.AddScoped<IAuthService, AuthService>();

        // Master Data
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<ISupplierService, SupplierService>();

        // Transaction Services
        services.AddScoped<IPurchaseService, PurchaseService>();
        services.AddScoped<ISalesService, SalesService>();
        services.AddScoped<ICollectionService, CollectionService>();

        // Inventory
        services.AddScoped<IInventoryService, InventoryService>();

        // Dashboard and Reports
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();

        // Helpers
        services.AddScoped<JwtTokenHelper>();

        // Password Hashing
        services.AddScoped<
            IPasswordHasher<User>,
            PasswordHasher<User>>();
        services.AddScoped<DashboardAnalyticsService>();
        return services;
    }
}
