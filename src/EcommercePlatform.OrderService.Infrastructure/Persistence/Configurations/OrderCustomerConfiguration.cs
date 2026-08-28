using EcommercePlatform.OrderService.Domain.Entities.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EcommercePlatform.OrderService.Infrastructure.Persistence.Configurations;

public sealed class OrderCustomerConfiguration : IEntityTypeConfiguration<OrderCustomer>
{
    public static readonly Guid SeedCustomerId = Guid.Parse("a1b2c3d4-e5f6-7890-abcd-ef1234567890");

    public void Configure(EntityTypeBuilder<OrderCustomer> builder)
    {
        builder.ToTable("OrderCustomers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.FullName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20)
            .IsRequired();

        builder.HasData(new
        {
            Id = SeedCustomerId,
            FullName = "Kaan Öztürk",
            Email = "test@customer.com",
            PhoneNumber = "+90555000000"
        });
    }
}
