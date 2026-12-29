using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MVC_Project.Configurations
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        void IEntityTypeConfiguration<Product>.Configure(EntityTypeBuilder<Product> builder)
        {
            //Product Brand one-to-many relationship
                builder.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict);

               builder.HasMany(p => p.OrderItems)
                .WithOne(oi => oi.Product)
                .HasForeignKey(oi => oi.ProductId);

            builder.Property(p => p.Name)
           .IsRequired()
           .HasMaxLength(100);

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            builder.HasData(
           new Product { Id = 1, Name = "Samsung Galaxy S24", Description = "Samsung smartphone", Price = 800, StockQuantity = 20, CategoryId = 1, BrandId = 1 },
           new Product { Id = 2, Name = "Samsung Tablet", Description = "Samsung tablet", Price = 450, StockQuantity = 15, CategoryId = 1, BrandId = 1 },
           new Product { Id = 3, Name = "Nike Shoes", Description = "Running sports shoes", Price = 120, StockQuantity = 30, CategoryId = 2, BrandId = 2 },
           new Product { Id = 4, Name = "Nike T-Shirt", Description = "Cotton sports t-shirt", Price = 35, StockQuantity = 50, CategoryId = 2, BrandId = 2 },
           new Product { Id = 5, Name = "Apple MacBook", Description = "Apple laptop", Price = 1500, StockQuantity = 10, CategoryId = 1, BrandId = 3 },
           new Product { Id = 6, Name = "Programming Book", Description = "C# programming book", Price = 40, StockQuantity = 25, CategoryId = 3, BrandId = 3 }
       );
        }
    }

}
