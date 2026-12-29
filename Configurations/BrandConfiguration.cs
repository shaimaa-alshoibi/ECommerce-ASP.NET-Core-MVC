using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace MVC_Project.Configurations
{


    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            builder.Property(b => b.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.Description)
                .IsRequired()
                .HasMaxLength(100);

            builder.HasData(
                new Brand { Id = 1, Name = "Samsung", Description = "Electronics brand" },
                new Brand { Id = 2, Name = "Nike", Description = "Sportswear brand" },
                new Brand { Id = 3, Name = "Apple", Description = "Technology brand" }
            );
        }
    }
}