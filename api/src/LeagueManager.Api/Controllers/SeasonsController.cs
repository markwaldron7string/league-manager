using LeagueManager.Api.Dtos;
using LeagueManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.Controllers;

[ApiController]
[Route("api/v1/leagues/{leagueId:int}/seasons")]
public class SeasonsController : ControllerBase
{
    private readonly ISeasonService _seasonService;

    public SeasonsController(ISeasonService seasonService)
    {
        _seasonService = seasonService;
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<SeasonResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<SeasonResponse>>> GetSeasons(
        int leagueId,
        CancellationToken cancellationToken)
    {
        var seasons = await _seasonService.GetSeasonsAsync(leagueId, cancellationToken);
        return Ok(seasons);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<SeasonResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SeasonResponse>> GetSeasonById(
        int leagueId,
        int id,
        CancellationToken cancellationToken)
    {
        var season = await _seasonService.GetSeasonByIdAsync(leagueId, id, cancellationToken);
        return Ok(season);
    }

    [HttpPost]
    [ProducesResponseType<SeasonResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<SeasonResponse>> CreateSeason(
        int leagueId,
        CreateSeasonRequest request,
        CancellationToken cancellationToken)
    {
        var season = await _seasonService.CreateSeasonAsync(leagueId, request, cancellationToken);
        return CreatedAtAction(
            nameof(GetSeasonById),
            new { leagueId, id = season.Id },
            season);
    }
}