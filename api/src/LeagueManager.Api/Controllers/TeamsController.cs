using LeagueManager.Api.Dtos;
using LeagueManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.Controllers;

[ApiController]
[Route("api/v1/leagues/{leagueId:int}/seasons/{seasonId:int}/divisions/{divisionId:int}/teams")]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpPost]
    [ProducesResponseType<TeamResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TeamResponse>> CreateTeam(
        int leagueId,
        int seasonId,
        int divisionId,
        CreateTeamRequest request,
        CancellationToken cancellationToken)
    {
        var team = await _teamService.CreateTeamAsync(
            leagueId,
            seasonId,
            divisionId,
            request,
            cancellationToken);

        return Created(
            $"/api/v1/leagues/{leagueId}/seasons/{seasonId}/divisions/{divisionId}/teams/{team.Id}",
            team);
    }
}
