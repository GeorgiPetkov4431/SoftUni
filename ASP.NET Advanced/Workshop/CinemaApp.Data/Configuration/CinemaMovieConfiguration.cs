using CinemaApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaApp.Data.Configuration
{
    public class CinemaMovieConfiguration : IEntityTypeConfiguration<CinemaMovie>
    {
        public static readonly IEnumerable<CinemaMovie> CinemaMoviesSeedData = new List<CinemaMovie>()
        {
            new CinemaMovie
            {
                Id = Guid.Parse("a1b2c3d4-e5f6-4789-a012-3456789abcde"),
                CinemaId = Guid.Parse("d8f6c4a1-8c4a-4a2d-9e1b-2e5b7c8f9011"),
                MovieId = Guid.Parse("4571bf2f-dbb3-446c-a92a-07cb77f47ed0"),
                AvailableTickets = 120,
                Showtime = new DateTime(2026, 1, 15, 18, 30, 0)
            },
            new CinemaMovie
            {
                Id = Guid.Parse("b2c3d4e5-f6a7-4890-b123-456789abcdef"),
                CinemaId = Guid.Parse("e7a5b3c2-9d5b-4b3e-8f2c-3f6c8d9a0122"),
                MovieId = Guid.Parse("e673a37c-8ffc-46bf-a66d-18b8078d7c94"),
                AvailableTickets = 100,
                Showtime = new DateTime(2026, 1, 16, 20, 0, 0)
            },
            new CinemaMovie
            {
                Id = Guid.Parse("c3d4e5f6-a7b8-4901-c234-56789abcdef0"),
                CinemaId = Guid.Parse("f6b4a2d3-0e6c-4c4f-9a3d-4a7d9e0b1233"),
                MovieId = Guid.Parse("2f22c0dd-f7b9-46c3-a753-0d076dafb489"),
                AvailableTickets = 80,
                Showtime = new DateTime(2026, 1, 17, 21, 15, 0)
            }
        };

        public void Configure(EntityTypeBuilder<CinemaMovie> builder)
        {
            builder.HasQueryFilter(cm => cm.Movie.IsDeleted == false
                                      && cm.Cinema.IsDeleted == false
                                      && cm.IsDeleted == false);

            builder
                .HasIndex(cm => new { cm.CinemaId, cm.MovieId, cm.Showtime })
                .IsUnique();

            builder.HasData(CinemaMoviesSeedData);
        }
    }
}
