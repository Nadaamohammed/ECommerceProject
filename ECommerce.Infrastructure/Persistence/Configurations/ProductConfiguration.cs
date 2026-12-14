using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {

        // Name
        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.HasIndex(x => x.Name);

        // Description
        builder.Property(p => p.Description)
            .IsRequired()
            .HasMaxLength(500);

        // Picture URL
        builder.Property(p => p.PictureUrl)
            .IsRequired()
            .HasMaxLength(500);

        // Price
        builder.Property(p => p.Price)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.HasIndex(x => x.Price);


        // Relationship with ProductBrand
        builder.HasOne(p => p.ProductBrand)
            .WithMany(pb => pb.products)
            .HasForeignKey(p => p.ProductBrandId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relationship with ProductType
        builder.HasOne(p => p.ProductType)
            .WithMany(pt => pt.products)
            .HasForeignKey(p => p.ProductTypeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
