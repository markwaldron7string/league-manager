using LeagueManager.Api.Dtos;

namespace LeagueManager.Api.Services;

public interface IDivisionService
{
    Task<DivisionResponse> CreateDivisionAsync(
        int leagueId,
        int seasonId,
        CreateDivisionRequest request,
        CancellationToken cancellationToken);

    Task<DivisionResponse> GetDivisionByIdAsync(
        int leagueId,
        int seasonId,
        int id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DivisionResponse>> GetDivisionsAsync(
        int leagueId,
        int seasonId,
        DivisionSort sort,
        CancellationToken cancellationToken);
}
