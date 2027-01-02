using System.ComponentModel.DataAnnotations;

namespace LeagueManager.Api.Dtos;

public record CreateTeamRequest(
    [Required][StringLength(100)] string Name);
