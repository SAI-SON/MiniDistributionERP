using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class PurchaseHeaderConfiguration
    : IEntityTypeConfiguration<PurchaseHeader>
{
    public void Configure(
        EntityTypeBuilder<PurchaseHeader> builder)
    {
        builder.ToTable("purchase_headers", table =>
        {
            table.HasCheckConstraint(
                "ck_purchase_headers_total",
                "total_amount >= 0");

            table.HasCheckConstraint(
                "ck_purchase_headers_request_id",
                "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PurchaseNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.PurchaseNumber)
            .IsUnique();

        builder.Property(x => x.PurchaseDate)
            .HasColumnType("date");

        builder.Property(x => x.SupplierInvoiceReference)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        builder.HasIndex(x => x.RequestId)
            .IsUnique();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(x => x.Supplier)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.Purchases)
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.PurchaseDate);

        builder.HasIndex(x => new
        {
            x.SupplierId,
            x.PurchaseDate
        });
    }
}
