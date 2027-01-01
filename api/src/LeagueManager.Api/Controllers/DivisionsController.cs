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

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DivisionResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<DivisionResponse>>> GetDivisions(
        int leagueId,
        int seasonId,
        CancellationToken cancellationToken,
        [FromQuery] DivisionSort sort = DivisionSort.Oldest)
    {
        var divisions = await _divisionService.GetDivisionsAsync(
            leagueId,
            seasonId,
            sort,
            cancellationToken);

        return Ok(divisions);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<DivisionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DivisionResponse>> GetDivisionById(
    int leagueId,
    int seasonId,
    int id,
    CancellationToken cancellationToken)
    {
        var division = await _divisionService.GetDivisionByIdAsync(
            leagueId,
            seasonId,
            id,
            cancellationToken);

        return Ok(division);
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

        return CreatedAtAction(
            nameof(GetDivisionById),
            new { leagueId, seasonId, id = division.Id },
            division);
    }
}
