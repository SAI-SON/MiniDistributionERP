using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class SalesHeaderConfiguration
    : IEntityTypeConfiguration<SalesHeader>
{
    public void Configure(EntityTypeBuilder<SalesHeader> builder)
    {
        builder.ToTable("sales_headers", table =>
        {
            table.HasCheckConstraint(
                "ck_sales_headers_payment_type",
                "payment_type IN ('Cash', 'Credit')");

            table.HasCheckConstraint(
                "ck_sales_headers_total",
                "total_amount >= 0");

            table.HasCheckConstraint(
                "ck_sales_headers_request_id",
                "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.InvoiceNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.InvoiceNumber)
            .IsUnique();

        builder.Property(x => x.SaleDate)
            .HasColumnType("date");

        builder.Property(x => x.PaymentType)
            .HasConversion<string>()
            .HasMaxLength(10)
            .IsRequired();

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.HasIndex(x => x.RequestId)
            .IsUnique();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.Sales)
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.SaleDate);

        builder.HasIndex(x => new
        {
            x.CustomerId,
            x.SaleDate
        });
    }
}
