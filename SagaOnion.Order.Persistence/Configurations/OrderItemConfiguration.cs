using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SagaOnion.Order.Domain.Entities;

namespace SagaOnion.Order.Persistence.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(x => x.Id).IsClustered(false);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.DateCreated, x.DateModified })
            .IsClustered(true)
            .HasDatabaseName("OrderItem_CI_Dt")
            ;
        builder.Property(x => x.ProductId).IsRequired();
        builder.Property(x => x.Price).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.Count).IsRequired();
    }
}
