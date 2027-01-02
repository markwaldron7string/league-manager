using LeagueManager.Api.Dtos;

namespace LeagueManager.Api.Services;

public interface ITeamService
{
    Task<TeamResponse> CreateTeamAsync(
        int leagueId,
        int seasonId,
        int divisionId,
        CreateTeamRequest request,
        CancellationToken cancellationToken);
}
