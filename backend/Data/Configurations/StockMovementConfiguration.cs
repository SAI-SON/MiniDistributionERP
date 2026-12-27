using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;
using DistributionERP.Enums;

namespace DistributionERP.Data.Configurations;

public class StockMovementConfiguration
    : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(
        EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements", table =>
        {
            table.HasCheckConstraint(
                "ck_stock_movements_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_stock_movements_balance",
                "stock_before >= 0 AND stock_after >= 0");

            table.HasCheckConstraint(
                "ck_stock_movements_reference",
                """
                (movement_type = 'IN'
                 AND purchase_line_id IS NOT NULL
                 AND sales_line_id IS NULL)
                OR
                (movement_type = 'OUT'
                 AND sales_line_id IS NOT NULL
                 AND purchase_line_id IS NULL)
                """);

            table.HasCheckConstraint(
                "ck_stock_movements_calculation",
                """
                (movement_type = 'IN'
                 AND stock_after = stock_before + quantity)
                OR
                (movement_type = 'OUT'
                 AND stock_after = stock_before - quantity)
                """);
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.MovementType)
            .HasConversion(
                value => value.ToString().ToUpperInvariant(),
                value => Enum.Parse<StockMovementType>(
                    value, true))
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.MovementDate)
            .HasColumnType("date");

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(x => x.Product)
            .WithMany(x => x.StockMovements)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.PurchaseLine)
            .WithOne(x => x.StockMovement)
            .HasForeignKey<StockMovement>(
                x => x.PurchaseLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.SalesLine)
            .WithOne(x => x.StockMovement)
            .HasForeignKey<StockMovement>(
                x => x.SalesLineId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PurchaseLineId)
            .IsUnique();

        builder.HasIndex(x => x.SalesLineId)
            .IsUnique();

        builder.HasIndex(x => new
        {
            x.ProductId,
            x.MovementDate
        });
    }
}
