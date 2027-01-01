using LeagueManager.Api.Data;
using LeagueManager.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Api.Services;

public static class ParentCheckExtensions
{
    public static async Task EnsureSeasonExistsAsync(
        this LeagueManagerDbContext db,
        int leagueId,
        int seasonId,
        CancellationToken cancellationToken)
    {
        var leagueExists = await db.Leagues
            .AnyAsync(league => league.Id == leagueId, cancellationToken);

        if (!leagueExists)
        {
            throw new NotFoundException($"League {leagueId} was not found.");
        }

        var seasonExists = await db.Seasons
            .AnyAsync(
                season => season.Id == seasonId && season.LeagueId == leagueId,
                cancellationToken);

        if (!seasonExists)
        {
            throw new NotFoundException($"Season {seasonId} was not found in league {leagueId}.");
        }
    }
}
