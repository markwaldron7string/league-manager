using LeagueManager.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LeagueManager.Api.Data.Configurations;

public class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.Property(team => team.Name)
            .HasMaxLength(100);

        builder.HasOne<Division>()
            .WithMany()
            .HasForeignKey(team => team.DivisionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(team => new { team.DivisionId, team.Name })
            .IsUnique();
    }
}
