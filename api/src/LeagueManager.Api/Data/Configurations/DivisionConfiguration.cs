using LeagueManager.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Api.Data.Configurations;

public class DivisionConfiguration : IEntityTypeConfiguration<Division>
{
    public void Configure(EntityTypeBuilder<Division> builder)
    {
        builder.Property(division => division.Name)
            .HasMaxLength(100);

        builder.HasOne<Season>()
            .WithMany()
            .HasForeignKey(division => division.SeasonId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(division => new { division.SeasonId, division.Name })
            .IsUnique();
    }
}
