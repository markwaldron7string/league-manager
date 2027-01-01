using System.Globalization;
using LeagueManager.Api.Data;
using LeagueManager.Api.Dtos;
using LeagueManager.Api.Exceptions;
using LeagueManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace LeagueManager.Api.Services;

public class DivisionService : IDivisionService
{
    private static readonly StringComparer NumberAwareComparer = StringComparer.Create(
        CultureInfo.InvariantCulture,
        CompareOptions.NumericOrdering);

    private readonly LeagueManagerDbContext _db;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<DivisionService> _logger;

    public DivisionService(
        LeagueManagerDbContext db,
        TimeProvider timeProvider,
        ILogger<DivisionService> logger)
    {
        _db = db;
        _timeProvider = timeProvider;
        _logger = logger;
    }

    public async Task<DivisionResponse> CreateDivisionAsync(
        int leagueId,
        int seasonId,
        CreateDivisionRequest request,
        CancellationToken cancellationToken)
    {
        await EnsureSeasonExistsAsync(leagueId, seasonId, cancellationToken);

        var name = request.Name.Trim();

        var nameTaken = await _db.Divisions
            .AnyAsync(
                division => division.SeasonId == seasonId && division.Name == name,
                cancellationToken);

        if (nameTaken)
        {
            throw new ConflictException(
                $"A division named \"{name}\" already exists in season {seasonId}.");
        }

        var now = _timeProvider.GetUtcNow().UtcDateTime;

        var division = new Division
        {
            SeasonId = seasonId,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now,
        };

        _db.Divisions.Add(division);
        await _db.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Created division {DivisionId} in season {SeasonId}",
            division.Id,
            seasonId);

        return new DivisionResponse(
            division.Id,
            division.SeasonId,
            division.Name);
    }

    public async Task<DivisionResponse> GetDivisionByIdAsync(
        int leagueId,
        int seasonId,
        int id,
        CancellationToken cancellationToken)
    {
        await EnsureSeasonExistsAsync(leagueId, seasonId, cancellationToken);

        var division = await _db.Divisions
            .AsNoTracking()
            .FirstOrDefaultAsync(
                division => division.Id == id && division.SeasonId == seasonId,
                cancellationToken)
            ?? throw new NotFoundException($"Division {id} was not found in season {seasonId}.");

        return new DivisionResponse(
            division.Id,
            division.SeasonId,
            division.Name);
    }

    public async Task<IReadOnlyList<DivisionResponse>> GetDivisionsAsync(
        int leagueId,
        int seasonId,
        DivisionSort sort,
        CancellationToken cancellationToken)
    {
        await EnsureSeasonExistsAsync(leagueId, seasonId, cancellationToken);

        var divisions = await _db.Divisions
            .AsNoTracking()
            .Where(division => division.SeasonId == seasonId)
            .ToListAsync(cancellationToken);

        var sorted = sort switch
        {
            DivisionSort.Oldest => divisions
                .OrderBy(division => division.CreatedAt)
                .ThenBy(division => division.Id),
            DivisionSort.Newest => divisions
                .OrderByDescending(division => division.CreatedAt)
                .ThenByDescending(division => division.Id),
            DivisionSort.NameAsc => divisions
                .OrderBy(division => division.Name, NumberAwareComparer)
                .ThenBy(division => division.Name, StringComparer.Ordinal),
            DivisionSort.NameDesc => divisions
                .OrderByDescending(division => division.Name, NumberAwareComparer)
                .ThenByDescending(division => division.Name, StringComparer.Ordinal),
            _ => throw new ArgumentOutOfRangeException(nameof(sort)),
        };

        return sorted
            .Select(division => new DivisionResponse(
                division.Id,
                division.SeasonId,
                division.Name))
            .ToList();
    }

    private async Task EnsureSeasonExistsAsync(
        int leagueId,
        int seasonId,
        CancellationToken cancellationToken)
    {
        var leagueExists = await _db.Leagues
            .AnyAsync(league => league.Id == leagueId, cancellationToken);

        if (!leagueExists)
        {
            throw new NotFoundException($"League {leagueId} was not found.");
        }

        var seasonExists = await _db.Seasons
            .AnyAsync(
                season => season.Id == seasonId && season.LeagueId == leagueId,
                cancellationToken);

        if (!seasonExists)
        {
            throw new NotFoundException($"Season {seasonId} was not found in league {leagueId}.");
        }
    }
}
