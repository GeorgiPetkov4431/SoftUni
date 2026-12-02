using CinemaApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaApp.Data.Configuration
{
    public class CinemaConfiguration : IEntityTypeConfiguration<Cinema>
    {
        public static readonly IEnumerable<Cinema> CinemasSeedData = new List<Cinema>()
        {
            new Cinema
            {
                Id = Guid.Parse("d8f6c4a1-8c4a-4a2d-9e1b-2e5b7c8f9011"),
                Name = "Cinema City",
                Location = "Sofia"
            },
            new Cinema
            {
                Id = Guid.Parse("e7a5b3c2-9d5b-4b3e-8f2c-3f6c8d9a0122"),
                Name = "Arena Cinema",
                Location = "Plovdiv"
            },
            new Cinema
            {
                Id = Guid.Parse("f6b4a2d3-0e6c-4c4f-9a3d-4a7d9e0b1233"),
                Name = "Grand Cinema",
                Location = "Varna"
            }
        };


        public void Configure(EntityTypeBuilder<Cinema> builder)
        {
            builder.HasQueryFilter(c => c.IsDeleted == false);

            builder.HasData(CinemasSeedData);
        }
    }
}
