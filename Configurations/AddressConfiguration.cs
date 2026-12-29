using MVC_Project.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MVC_Project.Configurations
{
    public class AddressConfiguration : IEntityTypeConfiguration<Address>
    {
        public void Configure(EntityTypeBuilder<Address> builder)
        {
            // Properties Configuration
            builder.Property(a => a.Street)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.City)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Details)
                .IsRequired()
                .HasMaxLength(100);

            // Relationship: Customer - Address
            builder.HasOne(a => a.Customer)
                .WithMany(c => c.Addresses)
                .HasForeignKey(a => a.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed Data
            builder.HasData(
                new Address
                {
                    Id = 1,
                    City = "Sana'a",
                    Street = "Hadda Street",
                    Details = "Near the main road",
                    CustomerId = 1
                },
                new Address
                {
                    Id = 2,
                    City = "Taiz",
                    Street = "Jamila Street",
                    Details = "Near the market",
                    CustomerId = 2
                },
                new Address
                {
                    Id = 3,
                    City = "Aden",
                    Street = "Mansoura Street",
                    Details = "Near the shopping center",
                    CustomerId = 3
                }
            );
        }
    }
}