using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class PurchaseLineConfiguration
    : IEntityTypeConfiguration<PurchaseLine>
{
    public void Configure(EntityTypeBuilder<PurchaseLine> builder)
    {
        builder.ToTable("purchase_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_purchase_lines_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_purchase_lines_rate",
                "purchase_rate >= 0");

            table.HasCheckConstraint(
                "ck_purchase_lines_amount",
                "line_amount = quantity * purchase_rate");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PurchaseRate)
            .HasPrecision(18, 2);

        builder.Property(x => x.LineAmount)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.Purchase)
            .WithMany(x => x.PurchaseLines)
            .HasForeignKey(x => x.PurchaseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.PurchaseLines)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PurchaseId);

        builder.HasIndex(x => x.ProductId);
    }
}
