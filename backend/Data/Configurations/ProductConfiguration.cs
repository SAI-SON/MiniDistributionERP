using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class ProductConfiguration
    : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", table =>
        {
            table.HasCheckConstraint(
                "ck_products_stock",
                "current_stock >= 0");

            table.HasCheckConstraint(
                "ck_products_purchase_rate",
                "purchase_rate >= 0");

            table.HasCheckConstraint(
                "ck_products_selling_rate",
                "selling_rate >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ProductCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(x => x.ProductCode)
            .IsUnique();

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Unit)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(x => x.PurchaseRate)
            .HasPrecision(18, 2);

        builder.Property(x => x.SellingRate)
            .HasPrecision(18, 2);

        builder.Property(x => x.CurrentStock)
            .HasDefaultValue(0);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CategoryId);

        builder.HasIndex(x => x.Name);
    }
}
