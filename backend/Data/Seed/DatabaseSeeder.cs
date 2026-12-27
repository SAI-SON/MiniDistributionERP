using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DistributionERP.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken ct = default)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        bool seedEnabled =
            configuration.GetValue<bool>("Seed:Enabled");

        if (!seedEnabled)
            return;

        await AdminSeeder.SeedAsync(
            context,
            configuration,
            ct);

        bool demoDataEnabled =
            configuration.GetValue<bool>("Seed:DemoData");

        if (demoDataEnabled)
        {
            await MasterDataSeeder.SeedAsync(context, ct);
        }
    }
}
