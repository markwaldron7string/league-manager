using System.Net;
using System.Net.Http.Json;
using LeagueManager.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.IntegrationTests.Controllers;

public class SeasonsControllerTests : IClassFixture<LeagueManagerApiFactory>, IAsyncLifetime
{
    private readonly LeagueManagerApiFactory _factory;
    private readonly HttpClient _client;

    public SeasonsControllerTests(LeagueManagerApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateSeason_ValidRequest_Returns201WithSeason()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var startDate = new DateOnly(2027, 3, 1);
        var endDate = new DateOnly(2027, 6, 30);
        var request = new CreateSeasonRequest("Spring Season", startDate, endDate);

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var season = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(season);
        Assert.InRange(season.Id, 1, int.MaxValue);
        Assert.Equal(league.Id, season.LeagueId);
        Assert.Equal(request.Name, season.Name);
        Assert.Equal(startDate, season.StartDate);
        Assert.Equal(endDate, season.EndDate);
    }

    [Fact]
    public async Task CreateSeason_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var request = new CreateSeasonRequest(
            "Spring Season",
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal($"League {missingLeagueId} was not found.", problem.Detail);
    }

    [Theory]
    [InlineData("Spring 2027")]
    [InlineData("spring 2027")]
    public async Task CreateSeason_DuplicateNameInSameLeague_Returns409(string duplicateName)
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        await CreateSeasonAsync(league.Id, "Spring 2027");
        var request = new CreateSeasonRequest(
            duplicateName,
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateSeason_SameNameInDifferentLeague_Returns201()
    {
        // Arrange
        var firstLeague = await CreateLeagueAsync("First League");
        var secondLeague = await CreateLeagueAsync("Second League");
        await CreateSeasonAsync(firstLeague.Id, "Spring 2027");

        var request = new CreateSeasonRequest(
            "Spring 2027",
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{secondLeague.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var season = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(season);
        Assert.Equal(secondLeague.Id, season.LeagueId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateSeason_EndDateNotAfterStartDate_Returns400(int daysAfterStart)
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");

        var startDate = new DateOnly(2026, 1, 1);
        var request = new CreateSeasonRequest(
            "Test Season",
            startDate,
            startDate.AddDays(daysAfterStart));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("EndDate", problem.Errors.Keys);
    }

    [Fact]
    public async Task CreateSeason_BlankName_Returns400()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var request = new CreateSeasonRequest(
            " ",
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);
    }

    [Fact]
    public async Task CreateSeason_MissingName_Returns400()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var request = new CreateSeasonRequest(
            null!,
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);
    }

    [Fact]
    public async Task CreateSeason_NameTooLong_Returns400()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var request = new CreateSeasonRequest(
            new string('a', 101),
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);
    }

    [Theory]
    [InlineData("StartDate")]
    [InlineData("EndDate")]
    public async Task CreateSeason_MissingDate_Returns400(string missingField)
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var validDate = new DateOnly(2027, 3, 1);
        var request = new CreateSeasonRequest(
            "Test Season",
            missingField == "StartDate" ? (DateOnly?)null : validDate,
            missingField == "EndDate" ? (DateOnly?)null : validDate.AddMonths(3));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(missingField, problem.Errors.Keys);
    }

    [Fact]
    public async Task CreateSeason_ValidRequest_ReturnsLocationOfNewSeason()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var request = new CreateSeasonRequest(
            "Spring Season",
            new DateOnly(2027, 3, 1),
            new DateOnly(2027, 6, 30));

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var createdSeason = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(createdSeason);

        var getResponse = await _client.GetAsync(response.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var season = await getResponse.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(season);
        Assert.Equal(createdSeason.Id, season.Id);
        Assert.Equal(createdSeason.LeagueId, season.LeagueId);
        Assert.Equal(createdSeason.Name, season.Name);
    }

    [Fact]
    public async Task GetSeasonById_ExistingSeason_Returns200WithSeason()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var season = await CreateSeasonAsync(league.Id, "Spring Season");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var actual = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(actual);
        Assert.Equal(season.Id, actual.Id);
        Assert.Equal(season.LeagueId, actual.LeagueId);
        Assert.Equal(season.Name, actual.Name);
        Assert.Equal(season.StartDate, actual.StartDate);
        Assert.Equal(season.EndDate, actual.EndDate);
    }

    [Fact]
    public async Task GetSeasonById_MissingSeason_Returns404()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var missingSeasonId = 99999;

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{missingSeasonId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(
            $"Season {missingSeasonId} was not found in league {league.Id}.",
            problem.Detail);
    }

    [Fact]
    public async Task GetSeasonById_SeasonInDifferentLeague_Returns404()
    {
        // Arrange
        var firstLeague = await CreateLeagueAsync("First League");
        var secondLeague = await CreateLeagueAsync("Second League");
        var season = await CreateSeasonAsync(firstLeague.Id, "Spring Season");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{secondLeague.Id}/seasons/{season.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(
            $"Season {season.Id} was not found in league {secondLeague.Id}.",
            problem.Detail);
    }

    [Fact]
    public async Task GetSeasonById_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var seasonId = 1;

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons/{seasonId}");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal($"League {missingLeagueId} was not found.", problem.Detail);
    }

    [Fact]
    public async Task GetSeasons_ExistingLeague_Returns200WithSeasons()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var season = await CreateSeasonAsync(league.Id, "Spring Season");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var seasons = await response.Content.ReadFromJsonAsync<List<SeasonResponse>>();
        Assert.NotNull(seasons);
        var actual = Assert.Single(seasons);
        Assert.Equal(season.Id, actual.Id);
        Assert.Equal(season.LeagueId, actual.LeagueId);
        Assert.Equal(season.Name, actual.Name);
        Assert.Equal(season.StartDate, actual.StartDate);
        Assert.Equal(season.EndDate, actual.EndDate);
    }

    [Fact]
    public async Task GetSeasons_SeasonsInOtherLeagues_AreNotReturned()
    {
        // Arrange
        var firstLeague = await CreateLeagueAsync("First League");
        var secondLeague = await CreateLeagueAsync("Second League");
        await CreateSeasonAsync(firstLeague.Id, "First League Season");
        await CreateSeasonAsync(secondLeague.Id, "Second League Season");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{firstLeague.Id}/seasons");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var seasons = await response.Content.ReadFromJsonAsync<List<SeasonResponse>>();
        Assert.NotNull(seasons);
        var actual = Assert.Single(seasons);
        Assert.Equal(firstLeague.Id, actual.LeagueId);
    }

    [Fact]
    public async Task GetSeasons_MultipleSeasons_SortedByStartDateNewestFirst()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");
        var older = await CreateSeasonAsync(
            league.Id,
            "Older Season",
            new DateOnly(2027, 3, 1));
        var newer = await CreateSeasonAsync(
            league.Id,
            "Newer Season",
            new DateOnly(2027, 6, 1));

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var seasons = await response.Content.ReadFromJsonAsync<List<SeasonResponse>>();
        Assert.NotNull(seasons);
        Assert.Equal(
            new[] { newer.Id, older.Id },
            seasons.Select(season => season.Id));
    }

    [Fact]
    public async Task GetSeasons_NoSeasons_ReturnsEmptyList()
    {
        // Arrange
        var league = await CreateLeagueAsync("Test League");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var seasons = await response.Content.ReadFromJsonAsync<List<SeasonResponse>>();
        Assert.NotNull(seasons);
        Assert.Empty(seasons);
    }

    [Fact]
    public async Task GetSeasons_MissingLeague_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal($"League {missingLeagueId} was not found.", problem.Detail);
    }

    private async Task<LeagueResponse> CreateLeagueAsync(string name)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/v1/leagues",
            new CreateLeagueRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var league = await response.Content.ReadFromJsonAsync<LeagueResponse>();
        Assert.NotNull(league);
        return league;
    }

    private async Task<SeasonResponse> CreateSeasonAsync(
        int leagueId,
        string name,
        DateOnly? startDate = null)
    {
        var actualStartDate = startDate ?? new DateOnly(2027, 3, 1);
        var request = new CreateSeasonRequest(
            name,
            actualStartDate,
            actualStartDate.AddMonths(3));
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{leagueId}/seasons",
            request);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var season = await response.Content.ReadFromJsonAsync<SeasonResponse>();
        Assert.NotNull(season);
        return season;
    }
}
