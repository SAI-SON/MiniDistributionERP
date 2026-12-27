using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class SalesLineConfiguration
    : IEntityTypeConfiguration<SalesLine>
{
    public void Configure(EntityTypeBuilder<SalesLine> builder)
    {
        builder.ToTable("sales_lines", table =>
        {
            table.HasCheckConstraint(
                "ck_sales_lines_quantity",
                "quantity > 0");

            table.HasCheckConstraint(
                "ck_sales_lines_rate",
                "selling_rate >= 0");

            table.HasCheckConstraint(
                "ck_sales_lines_amount",
                "line_amount = quantity * selling_rate");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SellingRate)
            .HasPrecision(18, 2);

        builder.Property(x => x.LineAmount)
            .HasPrecision(18, 2);

        builder.HasOne(x => x.Sale)
            .WithMany(x => x.SalesLines)
            .HasForeignKey(x => x.SaleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.SalesLines)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SaleId);

        builder.HasIndex(x => x.ProductId);
    }
}
