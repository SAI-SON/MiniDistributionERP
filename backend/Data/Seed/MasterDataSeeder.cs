using Microsoft.EntityFrameworkCore;
using DistributionERP.Models;

namespace DistributionERP.Data.Seed;

public static class MasterDataSeeder
{
    public static async Task SeedAsync(
        AppDbContext context,
        CancellationToken ct = default)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(ct);

        // Categories

        string[] categoryNames =
        {
            "Personal Care",
            "Food and Grocery",
            "Household Products",
            "Beverages",
            "Stationery"
        };

        var categories = new Dictionary<string, Category>();

        foreach (var name in categoryNames)
        {
            var category = await context.Categories
                .FirstOrDefaultAsync(x => x.Name == name, ct);

            if (category is null)
            {
                category = new Category
                {
                    Name = name,
                    IsActive = true
                };

                context.Categories.Add(category);
            }

            categories[name] = category;
        }

        await context.SaveChangesAsync(ct);

        // Products

        var products = new[]
        {
            ("PRD-001", "Product A - Soap", "Personal Care", "Piece", 80m, 100m),
            ("PRD-002", "Rice 1kg", "Food and Grocery", "Packet", 55m, 70m),
            ("PRD-003", "Laundry Powder", "Household Products", "Packet", 95m, 120m),
            ("PRD-004", "Shampoo", "Personal Care", "Bottle", 100m, 130m),
            ("PRD-005", "Toothpaste", "Personal Care", "Piece", 45m, 60m),
            ("PRD-006", "Biscuits", "Food and Grocery", "Packet", 8m, 10m),
            ("PRD-007", "Salt", "Food and Grocery", "Packet", 20m, 25m),
            ("PRD-008", "Wheat Flour", "Food and Grocery", "Packet", 40m, 50m),
            ("PRD-009", "Cooking Oil", "Food and Grocery", "Bottle", 120m, 145m),
            ("PRD-010", "Floor Cleaner", "Household Products", "Bottle", 80m, 100m),
            ("PRD-011", "Dishwash Liquid", "Household Products", "Bottle", 45m, 60m),
            ("PRD-012", "Handwash", "Personal Care", "Bottle", 60m, 80m),
            ("PRD-013", "Tea Powder", "Beverages", "Packet", 90m, 120m),
            ("PRD-014", "Coffee Powder", "Beverages", "Packet", 100m, 140m),
            ("PRD-015", "Fruit Juice", "Beverages", "Bottle", 30m, 40m),
            ("PRD-016", "Mineral Water", "Beverages", "Bottle", 12m, 20m),
            ("PRD-017", "Notebook", "Stationery", "Piece", 25m, 35m),
            ("PRD-018", "Ball Pen", "Stationery", "Piece", 7m, 10m),
            ("PRD-019", "Pencil", "Stationery", "Piece", 4m, 6m),
            ("PRD-020", "Eraser", "Stationery", "Piece", 3m, 5m)
        };

        foreach (var (code, name, categoryName,
                      unit, purchaseRate, sellingRate) in products)
        {
            var exists = await context.Products
                .AnyAsync(x => x.ProductCode == code, ct);

            if (exists)
                continue;

            context.Products.Add(new Product
            {
                ProductCode = code,
                Name = name,
                CategoryId = categories[categoryName].Id,
                Unit = unit,
                PurchaseRate = purchaseRate,
                SellingRate = sellingRate,
                CurrentStock = 0,
                IsActive = true
            });
        }

        // Suppliers

        string[] supplierNames =
        {
            "ABC Wholesale",
            "Demo FMCG Suppliers",
            "Demo Grocery Distributors",
            "Demo Household Traders",
            "Demo Stationery Suppliers"
        };

        for (int i = 0; i < supplierNames.Length; i++)
        {
            string code = $"SUP-{i + 1:D3}";

            var exists = await context.Suppliers
                .AnyAsync(x => x.SupplierCode == code, ct);

            if (exists)
                continue;

            context.Suppliers.Add(new Supplier
            {
                SupplierCode = code,
                Name = supplierNames[i],
                Mobile = "0000000000",
                Address = "Synthetic demo address",
                IsActive = true
            });
        }

        // Customers

        for (int i = 1; i <= 10; i++)
        {
            string code = $"CUS-{i:D3}";

            var exists = await context.Customers
                .AnyAsync(x => x.CustomerCode == code, ct);

            if (exists)
                continue;

            context.Customers.Add(new Customer
            {
                CustomerCode = code,
                ShopName = i == 1
                    ? "Sri Murugan Stores"
                    : $"Demo Retail Store {i}",
                ContactPerson = $"Demo Contact {i}",
                Mobile = "0000000000",
                Address = "Synthetic demo address",
                OutstandingBalance = 0,
                IsActive = true
            });
        }

        await context.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
    }
}
