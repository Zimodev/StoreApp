using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Domain.Customers.Entities;

namespace StoreApp.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.FullName)
        .IsRequired()
        .HasMaxLength(150);

        builder.Property(x => x.Email)
        .IsRequired();

        builder.HasIndex(x => x.Email)
        .IsUnique();

        builder.Property(x => x.PhoneNumber)
        .HasMaxLength(11);

        builder.Property(x => x.CreatedAt)
        .HasDefaultValueSql("GETUTCDATE()");

    }
}