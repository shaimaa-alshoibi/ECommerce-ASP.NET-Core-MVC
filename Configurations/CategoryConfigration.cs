using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace MVC_Project.Configurations
{
    public class CategoryConfigration : IEntityTypeConfiguration<Category>
    {  
            void IEntityTypeConfiguration<Category>.Configure(EntityTypeBuilder<Category> builder)
            {
              
               builder.HasMany(p => p.Products)
               .WithOne(oi => oi.Category)
               .HasForeignKey(oi => oi.CategoryId)
               .OnDelete(DeleteBehavior.Restrict);

                builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

                builder.Property(c => c.Description)
                    .IsRequired()
                    .HasMaxLength(100);

                builder.HasData(
                    new Category { Id = 1, Name = "Electronics", Description = "Electronic devices" },
                    new Category { Id = 2, Name = "Clothing", Description = "Clothes and fashion" },
                    new Category { Id = 3, Name = "Books", Description = "Books and education" }
            );

        }

    }
}
