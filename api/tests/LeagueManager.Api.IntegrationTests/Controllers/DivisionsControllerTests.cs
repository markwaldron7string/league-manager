using System.Net;
using System.Net.Http.Json;
using LeagueManager.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace LeagueManager.Api.IntegrationTests.Controllers;

public class DivisionsControllerTests : IClassFixture<LeagueManagerApiFactory>, IAsyncLifetime
{
    private readonly LeagueManagerApiFactory _factory;
    private readonly HttpClient _client;

    public DivisionsControllerTests(LeagueManagerApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public Task InitializeAsync() => _factory.ResetDatabaseAsync();

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateDivision_ValidRequest_Returns201WithDivision()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var request = new CreateDivisionRequest("U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions",
            request);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var division = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        Assert.NotNull(division);
        Assert.InRange(division.Id, 1, int.MaxValue);
        Assert.Equal(season.Id, division.SeasonId);
        Assert.Equal(request.Name, division.Name);
    }

    [Fact]
    public async Task CreateDivision_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons/{season.Id}/divisions",
            new CreateDivisionRequest("U10"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal($"League {missingLeagueId} was not found.", problem.Detail);
    }

    [Fact]
    public async Task CreateDivision_SeasonNotFound_Returns404()
    {
        // Arrange
        var missingSeasonId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{missingSeasonId}/divisions",
            new CreateDivisionRequest("U10"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(
            $"Season {missingSeasonId} was not found in league {league.Id}.",
            problem.Detail);
    }

    [Fact]
    public async Task CreateDivision_SeasonInDifferentLeague_Returns404()
    {
        // Arrange
        var firstLeague = await _client.CreateLeagueAsync("First League");
        var secondLeague = await _client.CreateLeagueAsync("Second League");
        var season = await _client.CreateSeasonAsync(firstLeague.Id, "Spring 2027");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{secondLeague.Id}/seasons/{season.Id}/divisions",
            new CreateDivisionRequest("U10"));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(
            $"Season {season.Id} was not found in league {secondLeague.Id}.",
            problem.Detail);
    }

    [Theory]
    [InlineData("U10")]
    [InlineData("u10")]
    public async Task CreateDivision_DuplicateNameInSameSeason_Returns409(string duplicateName)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        await CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions",
            new CreateDivisionRequest(duplicateName));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task CreateDivision_SameNameInDifferentSeason_Returns201()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var firstSeason = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var secondSeason = await _client.CreateSeasonAsync(league.Id, "Fall 2027");
        await CreateDivisionAsync(league.Id, firstSeason.Id, "U10");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{secondSeason.Id}/divisions",
            new CreateDivisionRequest("U10"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var division = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        Assert.NotNull(division);
        Assert.Equal(secondSeason.Id, division.SeasonId);
    }

    public static TheoryData<string?> InvalidNames => new()
    {
        null,
        " ",
        new string('a', 101),
    };

    [Theory]
    [MemberData(nameof(InvalidNames))]
    public async Task CreateDivision_InvalidName_Returns400(string? name)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions",
            new CreateDivisionRequest(name!));

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("Name", problem.Errors.Keys);
    }

    [Fact]
    public async Task CreateDivision_ValidRequest_ReturnsLocationOfNewDivision()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions",
            new CreateDivisionRequest("U10"));

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        var fetched = await _client.GetFromJsonAsync<DivisionResponse>(response.Headers.Location);
        Assert.NotNull(created);
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task GetDivisionById_ExistingDivision_Returns200WithDivision()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var created = await CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions/{created.Id}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var division = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        Assert.Equal(created, division);
    }

    [Fact]
    public async Task GetDivisionById_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons/{season.Id}/divisions/{division.Id}");

        // Assert
        await AssertNotFoundAsync(response, $"League {missingLeagueId} was not found.");
    }

    [Fact]
    public async Task GetDivisionById_SeasonNotFound_Returns404()
    {
        // Arrange
        var missingSeasonId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var division = await CreateDivisionAsync(league.Id, season.Id, "U10");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{missingSeasonId}/divisions/{division.Id}");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Season {missingSeasonId} was not found in league {league.Id}.");
    }

    [Fact]
    public async Task GetDivisionById_SeasonInDifferentLeague_Returns404()
    {
        // Arrange
        var firstLeague = await _client.CreateLeagueAsync("First League");
        var secondLeague = await _client.CreateLeagueAsync("Second League");
        var season = await _client.CreateSeasonAsync(firstLeague.Id, "Spring 2027");
        var division = await CreateDivisionAsync(firstLeague.Id, season.Id, "U10");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{secondLeague.Id}/seasons/{season.Id}/divisions/{division.Id}");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Season {season.Id} was not found in league {secondLeague.Id}.");
    }

    [Fact]
    public async Task GetDivisionById_DivisionNotFound_Returns404()
    {
        // Arrange
        var missingDivisionId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions/{missingDivisionId}");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Division {missingDivisionId} was not found in season {season.Id}.");
    }

    [Fact]
    public async Task GetDivisionById_DivisionInDifferentSeason_Returns404()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var firstSeason = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var secondSeason = await _client.CreateSeasonAsync(league.Id, "Fall 2027");
        var division = await CreateDivisionAsync(league.Id, firstSeason.Id, "U10");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{secondSeason.Id}/divisions/{division.Id}");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Division {division.Id} was not found in season {secondSeason.Id}.");
    }

    [Theory]
    [InlineData("", new[] { "U10", "U9", "U14" })]
    [InlineData("?sort=oldest", new[] { "U10", "U9", "U14" })]
    [InlineData("?sort=newest", new[] { "U14", "U9", "U10" })]
    [InlineData("?sort=nameAsc", new[] { "U9", "U10", "U14" })]
    [InlineData("?sort=nameDesc", new[] { "U14", "U10", "U9" })]
    public async Task GetDivisions_SortValue_ReturnsDivisionsInThatOrder(
        string query,
        string[] expectedNames)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        await CreateDivisionAsync(league.Id, season.Id, "U10");
        await CreateDivisionAsync(league.Id, season.Id, "U9");
        await CreateDivisionAsync(league.Id, season.Id, "U14");

        // Act
        var divisions = await _client.GetFromJsonAsync<List<DivisionResponse>>(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions{query}");

        // Assert
        Assert.NotNull(divisions);
        Assert.Equal(expectedNames, divisions.Select(division => division.Name));
    }

    [Theory]
    [InlineData("nameAsc", new[] { "Group 2 Boys", "Group 10 Boys" })]
    [InlineData("nameDesc", new[] { "Group 10 Boys", "Group 2 Boys" })]
    public async Task GetDivisions_NumberInsideName_SortsByTheNumber(
        string sort,
        string[] expectedNames)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        await CreateDivisionAsync(league.Id, season.Id, "Group 10 Boys");
        await CreateDivisionAsync(league.Id, season.Id, "Group 2 Boys");

        // Act
        var divisions = await _client.GetFromJsonAsync<List<DivisionResponse>>(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions?sort={sort}");

        // Assert
        Assert.NotNull(divisions);
        Assert.Equal(expectedNames, divisions.Select(division => division.Name));
    }

    [Theory]
    [InlineData("nameAsc", new[] { "U09", "U9" })]
    [InlineData("nameDesc", new[] { "U9", "U09" })]
    public async Task GetDivisions_SameNumberWithLeadingZero_ReturnsPredictableOrder(
        string sort,
        string[] expectedNames)
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        await CreateDivisionAsync(league.Id, season.Id, "U9");
        await CreateDivisionAsync(league.Id, season.Id, "U09");

        // Act
        var divisions = await _client.GetFromJsonAsync<List<DivisionResponse>>(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions?sort={sort}");

        // Assert
        Assert.NotNull(divisions);
        Assert.Equal(expectedNames, divisions.Select(division => division.Name));
    }

    [Fact]
    public async Task GetDivisions_TwoSeasons_ReturnsOnlyDivisionsInThatSeason()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var firstSeason = await _client.CreateSeasonAsync(league.Id, "Spring 2027");
        var secondSeason = await _client.CreateSeasonAsync(league.Id, "Fall 2027");
        var expected = await CreateDivisionAsync(league.Id, firstSeason.Id, "U10");
        await CreateDivisionAsync(league.Id, secondSeason.Id, "U12");

        // Act
        var divisions = await _client.GetFromJsonAsync<List<DivisionResponse>>(
            $"/api/v1/leagues/{league.Id}/seasons/{firstSeason.Id}/divisions");

        // Assert
        Assert.NotNull(divisions);
        Assert.Equal(expected, Assert.Single(divisions));
    }

    [Fact]
    public async Task GetDivisions_NoDivisions_ReturnsEmptyList()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var divisions = await response.Content.ReadFromJsonAsync<List<DivisionResponse>>();
        Assert.NotNull(divisions);
        Assert.Empty(divisions);
    }

    [Fact]
    public async Task GetDivisions_UnknownSort_Returns400()
    {
        // Arrange
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{season.Id}/divisions?sort=banana");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains("sort", problem.Errors.Keys);
    }

    [Fact]
    public async Task GetDivisions_LeagueNotFound_Returns404()
    {
        // Arrange
        var missingLeagueId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");
        var season = await _client.CreateSeasonAsync(league.Id, "Spring 2027");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{missingLeagueId}/seasons/{season.Id}/divisions");

        // Assert
        await AssertNotFoundAsync(response, $"League {missingLeagueId} was not found.");
    }

    [Fact]
    public async Task GetDivisions_SeasonNotFound_Returns404()
    {
        // Arrange
        var missingSeasonId = 99999;
        var league = await _client.CreateLeagueAsync("Test League");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{league.Id}/seasons/{missingSeasonId}/divisions");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Season {missingSeasonId} was not found in league {league.Id}.");
    }

    [Fact]
    public async Task GetDivisions_SeasonInDifferentLeague_Returns404()
    {
        // Arrange
        var firstLeague = await _client.CreateLeagueAsync("First League");
        var secondLeague = await _client.CreateLeagueAsync("Second League");
        var season = await _client.CreateSeasonAsync(firstLeague.Id, "Spring 2027");

        // Act
        var response = await _client.GetAsync(
            $"/api/v1/leagues/{secondLeague.Id}/seasons/{season.Id}/divisions");

        // Assert
        await AssertNotFoundAsync(
            response,
            $"Season {season.Id} was not found in league {secondLeague.Id}.");
    }

    private static async Task AssertNotFoundAsync(
        HttpResponseMessage response,
        string expectedDetail)
    {
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(expectedDetail, problem.Detail);
    }

    private async Task<DivisionResponse> CreateDivisionAsync(
        int leagueId,
        int seasonId,
        string name)
    {
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/leagues/{leagueId}/seasons/{seasonId}/divisions",
            new CreateDivisionRequest(name));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var division = await response.Content.ReadFromJsonAsync<DivisionResponse>();
        Assert.NotNull(division);
        return division;
    }
}
