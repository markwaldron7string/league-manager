using System.Net;
using System.Net.Http.Json;
using LeagueManager.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.IntegrationTests.Controllers;

public class TeamsControllerTests : IClassFixture<LeagueManagerApiFactory>, IAsyncLifetime
{
    private readonly LeagueManagerApiFactory _factory;
    private readonly HttpClient _client;

    public TeamsControllerTests(LeagueManagerApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateTeam_ValidRequest_Returns201WithTeam()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");
        var request = new CreateTeamRequest("Tigers");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, season.Id, division.Id),
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var team = await response.Content.ReadFromJsonAsync<TeamResponse>();
        Assert.NotNull(team);
        Assert.InRange(team.Id, 1, int.MaxValue);
        Assert.Equal(division.Id, team.DivisionId);
        Assert.Equal(request.Name, team.Name);
    }

    [Fact]
    public async Task CreateTeam_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(missingLeagueId, season.Id, division.Id),
            new CreateTeamRequest("Tigers"));

        // Assert
        await AssertNotFoundAsync(response, $"League {missingLeagueId} was not found.");
    }

    [Fact]
    public async Task CreateTeam_SeasonNotFound_Returns404()
    {
        // Arrange
        var missingSeasonId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, missingSeasonId, division.Id),
            new CreateTeamRequest("Tigers"));

        // Assert
        await AssertNotFoundAsync(response, $"Season {missingSeasonId} was not found in league {league.Id}.");
    }

    [Fact]
    public async Task CreateTeam_SeasonInDifferentLeague_Returns404()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("First League");
        var otherLeague = await _client.CreateLeagueAsync("Second League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(otherLeague.Id, season.Id, division.Id),
            new CreateTeamRequest("Tigers"));

        // Assert
        await AssertNotFoundAsync(response, $"Season {season.Id} was not found in league {otherLeague.Id}.");
    }

    [Fact]
    public async Task CreateTeam_DivisionNotFound_Returns404()
    {
        // Arrange
        var missingDivisionId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, season.Id, missingDivisionId),
            new CreateTeamRequest("Tigers"));

        // Assert
        await AssertNotFoundAsync(response, $"Division {missingDivisionId} was not found in season {season.Id}.");
    }

    [Fact]
    public async Task CreateTeam_DivisionInDifferentSeason_Returns404()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var otherSeason = await _client.CreateSeasonAsync(league.Id, "Fall 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, otherSeason.Id, division.Id),
            new CreateTeamRequest("Tigers"));

        // Assert
        await AssertNotFoundAsync(response, $"Division {division.Id} was not found in season {otherSeason.Id}.");
    }

    [Theory]
    [InlineData("Tigers")]
    [InlineData("tigers")]
    public async Task CreateTeam_DuplicateNameInSameDivision_Returns409(string duplicateName)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");
        var url = TeamsUrl(league.Id, season.Id, division.Id);
        var firstResponse = await _client.PostAsJsonAsync(url, new CreateTeamRequest("Tigers"));
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // Act
        var response = await _client.PostAsJsonAsync(url, new CreateTeamRequest(duplicateName));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateTeam_SameNameInDifferentDivision_Returns201()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var firstDivision = await _client.CreateDivisionAsync(league.Id, season.Id, "U8");
        var secondDivision = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");
        var firstResponse = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, season.Id, firstDivision.Id),
            new CreateTeamRequest("Tigers"));
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, season.Id, secondDivision.Id),
            new CreateTeamRequest("Tigers"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var team = await response.Content.ReadFromJsonAsync<TeamResponse>();
        Assert.NotNull(team);
        Assert.Equal(secondDivision.Id, team.DivisionId);
    }

    public static TheoryData<string?> InvalidNames => new()
    {
        null,
        " ",
        new string('a', 101),
    };

    [Theory]
    [MemberData(nameof(InvalidNames))]
    public async Task CreateTeam_InvalidName_Returns400(string? name)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await _client.CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            TeamsUrl(league.Id, season.Id, division.Id),
            new CreateTeamRequest(name!));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);
    }

    private static string TeamsUrl(int leagueId, int seasonId, int divisionId) =>
        $"/api/v1/leagues/{leagueId}/seasons/{seasonId}/divisions/{divisionId}/teams";

    private static async Task AssertNotFoundAsync(
        HttpResponseMessage response,
        string expectedDetail)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(expectedDetail, problem.Detail);
    }
}
