using Microsoft.EntityFrameworkCore;
using DistributionERP.Models;
using System.Text.RegularExpressions;

namespace DistributionERP.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Supplier> Suppliers => Set<Supplier>();

    public DbSet<PurchaseHeader> PurchaseHeaders =>
        Set<PurchaseHeader>();

    public DbSet<PurchaseLine> PurchaseLines =>
        Set<PurchaseLine>();

    public DbSet<SalesHeader> SalesHeaders =>
        Set<SalesHeader>();

    public DbSet<SalesLine> SalesLines =>
        Set<SalesLine>();

    public DbSet<Collection> Collections =>
        Set<Collection>();

    public DbSet<StockMovement> StockMovements =>
        Set<StockMovement>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);

        // PascalCase to snake_case column names
        foreach (var entity in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entity.GetProperties())
            {
                property.SetColumnName(
                    ToSnakeCase(property.Name));
            }
        }
    }

    private static string ToSnakeCase(string name)
    {
        return Regex.Replace(
            name,
            "([a-z0-9])([A-Z])",
            "$1_$2"
        ).ToLowerInvariant();
    }
}
