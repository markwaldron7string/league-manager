using System.ComponentModel.DataAnnotations;

namespace LeagueManager.Api.Dtos;

public record CreateDivisionRequest(
    [Required][StringLength(100)] string Name);
