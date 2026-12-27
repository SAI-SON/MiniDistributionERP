using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DistributionERP.Models;

namespace DistributionERP.Data.Configurations;

public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers", table =>
        {
            table.HasCheckConstraint(
                "ck_customers_outstanding",
                "outstanding_balance >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CustomerCode)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(x => x.CustomerCode)
            .IsUnique();

        builder.Property(x => x.ShopName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.ContactPerson)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Mobile)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.Address)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(x => x.OutstandingBalance)
            .HasPrecision(18, 2)
            .HasDefaultValue(0m);

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .HasDefaultValueSql("now()");

        builder.HasIndex(x => x.ShopName);
    }
}
