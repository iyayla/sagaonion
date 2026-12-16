using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace SagaOnion.Order.Persistence.Configurations;

internal class OrderConfiguration : IEntityTypeConfiguration<Domain.Entities.Order>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.Order> builder)
    {
        builder.HasKey(x => x.Id).IsClustered(false);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => new { x.DateCreated, x.DateModified })
            .IsClustered(true)
            .HasDatabaseName("Order_CI_Dt")
            ;
        builder.Property(x => x.FailMessage).HasMaxLength(255);
        builder.OwnsOne(x => x.Address, address =>
        {
            address.Property(x => x.Province).HasMaxLength(50).IsRequired();
            address.Property(x => x.District).HasMaxLength(50).IsRequired();
            address.Property(x => x.Line).HasMaxLength(200).IsRequired();
        });
    }
}
