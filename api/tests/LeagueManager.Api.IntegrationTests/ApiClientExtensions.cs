using System.Net;
using System.Net.Http.Json;
using LeagueManager.Api.Dtos;

namespace LeagueManager.Api.IntegrationTests;

public static class ApiClientExtensions
{
    public static async Task<LeagueResponse> CreateLeagueAsync(
        this HttpClient client,
        string name)
    {
        var response = await client.PostAsJsonAsync(
            "/api/v1/leagues",
            new CreateLeagueRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var league = await response.Content.ReadFromJsonAsync<LeagueResponse>();
        Assert.NotNull(league);
        return league;
    }

    public static async Task<SeasonResponse> CreateSeasonAsync(
        this HttpClient client,
        int leagueId,
        string name,
        DateOnly? startDate = null)
    {
        var actualStartDate = startDate ?? new DateOnly(2027, 3, 1);
        var request = new CreateSeasonRequest(
            name,
            actualStartDate,
            actualStartDate.AddMonths(3));
        var response = await client.PostAsJsonAsync(
            $"/api/v1/leagues/{leagueId}/seasons",
            request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var season = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(season);
        return season;
    }

    public static async Task<DivisionResponse> CreateDivisionAsync(
        this HttpClient client,
        int leagueId,
        int seasonId,
        string name)
    {
        var response = await client.PostAsJsonAsync(
            $"/api/v1/leagues/{leagueId}/seasons/{seasonId}/divisions",
            new CreateDivisionRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var division = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        Assert.NotNull(division);
        return division;
    }
}
