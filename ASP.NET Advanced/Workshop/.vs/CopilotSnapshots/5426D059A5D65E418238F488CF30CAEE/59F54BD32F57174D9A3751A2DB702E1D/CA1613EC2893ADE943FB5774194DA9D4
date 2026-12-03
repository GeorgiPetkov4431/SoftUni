using CinemaApp.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CinemaApp.Data.Configuration
{
    public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
    {
        public static readonly IEnumerable<Ticket> TicketsSeedData = new List<Ticket>()
        {
            new Ticket
            {
                Id = Guid.Parse("d1e2f3a4-b5c6-4789-d012-3456789abcde"),
                Price = 12.50M,
                ProjectionId = Guid.Parse("a1b2c3d4-e5f6-4789-a012-3456789abcde")
            },
            new Ticket
            {
                Id = Guid.Parse("e2f3a4b5-c6d7-4890-e123-456789abcdef"),
                Price = 14.00M,
                ProjectionId = Guid.Parse("b2c3d4e5-f6a7-4890-b123-456789abcdef")
            },
            new Ticket
            {
                Id = Guid.Parse("f3a4b5c6-d7e8-4901-f234-56789abcdef0"),
                Price = 15.50M,
                ProjectionId = Guid.Parse("c3d4e5f6-a7b8-4901-c234-56789abcdef0")
            }
        };

        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasData(TicketsSeedData);
            builder.HasQueryFilter(t => t.Projection.IsDeleted == false);
        }
    }
}
