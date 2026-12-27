using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;
using DistributionERP.Enums;

namespace DistributionERP.Data.Configurations;

public class CollectionConfiguration
    : IEntityTypeConfiguration<Collection>
{
    public void Configure(EntityTypeBuilder<Collection> builder)
    {
        builder.ToTable("collections", table =>
        {
            table.HasCheckConstraint(
                "ck_collections_amount",
                "collection_amount > 0");

            table.HasCheckConstraint(
                "ck_collections_payment_mode",
                "payment_mode IN ('Cash', 'UPI', 'Bank Transfer')");

            table.HasCheckConstraint(
                "ck_collections_outstanding",
                "outstanding_before >= collection_amount " +
                "AND outstanding_after >= 0 " +
                "AND outstanding_after = " +
                "outstanding_before - collection_amount");

            table.HasCheckConstraint(
                "ck_collections_request_id",
                "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ReceiptNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(x => x.ReceiptNumber)
            .IsUnique();

        builder.Property(x => x.CollectionDate)
            .HasColumnType("date");

        builder.Property(x => x.CollectionAmount)
            .HasPrecision(18, 2);

        builder.Property(x => x.OutstandingBefore)
            .HasPrecision(18, 2);

        builder.Property(x => x.OutstandingAfter)
            .HasPrecision(18, 2);

        builder.Property(x => x.PaymentMode)
            .HasConversion(
                value => value == PaymentMode.BankTransfer
                    ? "Bank Transfer"
                    : value.ToString(),
                value => value == "Bank Transfer"
                    ? PaymentMode.BankTransfer
                    : Enum.Parse<PaymentMode>(value))
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.Remarks)
            .HasMaxLength(300);

        builder.HasIndex(x => x.RequestId)
            .IsUnique();

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Collections)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByUser)
            .WithMany(x => x.Collections)
            .HasForeignKey(x => x.CreatedBy)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.CollectionDate);

        builder.HasIndex(x => new
        {
            x.CustomerId,
            x.CollectionDate
        });
    }
}
