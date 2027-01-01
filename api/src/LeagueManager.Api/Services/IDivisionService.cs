using LeagueManager.Api.Dtos;

namespace LeagueManager.Api.Services;

public interface IDivisionService
{
    Task<DivisionResponse> CreateDivisionAsync(
        int leagueId,
        int seasonId,
        CreateDivisionRequest request,
        CancellationToken cancellationToken);
}
