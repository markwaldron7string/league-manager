namespace LeagueManager.Api.Models;

public class Division
{
    public int Id { get; set; }
    public int SeasonId { get; set; }
    public required string Name { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
