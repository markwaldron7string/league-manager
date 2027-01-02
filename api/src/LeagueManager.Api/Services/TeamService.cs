using LeagueManager.Api.Data;
using LeagueManager.Api.Dtos;
using LeagueManager.Api.Exceptions;
using LeagueManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Api.Services;

public class TeamService : ITeamService
{
    private readonly LeagueManagerDbContext _db;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<TeamService> _logger;

    public TeamService(
        LeagueManagerDbContext db,
        TimeProvider timeProvider,
        ILogger<TeamService> logger)
    {
        _db = db;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<TeamResponse> CreateTeamAsync(
        int leagueId,
        int seasonId,
        int divisionId,
        CreateTeamRequest request,
        CancellationToken cancellationToken)
    {
        await _db.EnsureDivisionExistsAsync(leagueId, seasonId, divisionId, cancellationToken);

        var name = request.Name.Trim();

        var nameTaken = await _db.Teams
            .AnyAsync(
                team => team.DivisionId == divisionId && team.Name == name,
                cancellationToken);

        if (nameTaken)
        {
            throw new ConflictException(
                $"A team named \"{name}\" already exists in division {divisionId}.");
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var team = new Team
        {
            DivisionId = divisionId,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _db.Teams.Add(team);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created team {TeamId} in division {DivisionId}",
            team.Id,
            divisionId);

        return new TeamResponse(
            team.Id,
            team.DivisionId,
            team.Name);
    }
}
