using LeagueManager.Api.Dtos;

namespace LeagueManager.Api.Services;

public interface ISeasonService
{
    Task<SeasonResponse> CreateSeasonAsync(
        int leagueId,
        CreateSeasonRequest request,
        CancellationToken cancellationToken);

    Task<SeasonResponse> GetSeasonByIdAsync(
        int leagueId,
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SeasonResponse>> GetSeasonsAsync(
        int leagueId,
        CancellationToken cancellationToken);
}