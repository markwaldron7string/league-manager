using LeagueManager.Api.Dtos;
using LeagueManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.Controllers;

[ApiController]
[Route("api/v1/leagues/{leagueId:int}/seasons/{seasonId:int}/divisions")]
public class DivisionsController : ControllerBase
{
    private readonly IDivisionService _divisionService;

    public DivisionsController(IDivisionService divisionService)
    {
        _divisionService = divisionService;
    }

    [HttpPost]
    [ProducesResponseType<DivisionResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DivisionResponse>> CreateDivision(
        int leagueId,
        int seasonId,
        CreateDivisionRequest request,
        CancellationToken cancellationToken)
    {
        var division = await _divisionService.CreateDivisionAsync(
            leagueId,
            seasonId,
            request,
            cancellationToken);

        return Created(
            $"/api/v1/leagues/{leagueId}/seasons/{seasonId}/divisions/{division.Id}",
            division);
    }
}
