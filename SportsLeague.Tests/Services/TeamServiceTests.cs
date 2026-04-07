using Microsoft.Extensions.Logging;
using Moq;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Services;
using Xunit;

namespace SportsLeague.Tests.Services;

/// <summary>
/// Pruebas unitarias para TeamService.
/// Cubre el checklist de Fase 2 – sección 7 (Services).
/// </summary>
public class TeamServiceTests
{
    private readonly Mock<ITeamRepository> _teamRepositoryMock;
    private readonly Mock<ILogger<TeamService>> _loggerMock;
    private readonly TeamService _teamService;

    public TeamServiceTests()
    {
        _teamRepositoryMock = new Mock<ITeamRepository>();
        _loggerMock = new Mock<ILogger<TeamService>>();
        _teamService = new TeamService(_teamRepositoryMock.Object, _loggerMock.Object);
    }

    // ─── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsAllTeams()
    {
        var teams = new List<Team>
        {
            new Team { Id = 1, Name = "Team A" },
            new Team { Id = 2, Name = "Team B" }
        };
        _teamRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(teams);

        var result = await _teamService.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    // ─── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsTeam()
    {
        var team = new Team { Id = 1, Name = "Team A" };
        _teamRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(team);

        var result = await _teamService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Team A", result!.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        _teamRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Team?)null);

        var result = await _teamService.GetByIdAsync(99);

        Assert.Null(result);
    }

    // ─── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_UniqueTeamName_CreatesSuccessfully()
    {
        var newTeam = new Team { Name = "Nuevo FC", City = "Quito" };
        _teamRepositoryMock.Setup(r => r.GetByNameAsync("Nuevo FC")).ReturnsAsync((Team?)null);
        _teamRepositoryMock.Setup(r => r.CreateAsync(newTeam)).ReturnsAsync(newTeam);

        var result = await _teamService.CreateAsync(newTeam);

        Assert.Equal("Nuevo FC", result.Name);
        _teamRepositoryMock.Verify(r => r.CreateAsync(newTeam), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateTeamName_ThrowsInvalidOperationException()
    {
        var existing = new Team { Id = 1, Name = "Equipo Existente" };
        var newTeam = new Team { Name = "Equipo Existente" };
        _teamRepositoryMock.Setup(r => r.GetByNameAsync("Equipo Existente")).ReturnsAsync(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _teamService.CreateAsync(newTeam));
    }

    // ─── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingTeamSameName_UpdatesSuccessfully()
    {
        var existing = new Team { Id = 1, Name = "Team A", City = "City A" };
        var updated = new Team { Name = "Team A", City = "New City" };
        _teamRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await _teamService.UpdateAsync(1, updated);

        Assert.Equal("New City", existing.City);
        _teamRepositoryMock.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingTeam_ThrowsKeyNotFoundException()
    {
        _teamRepositoryMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Team?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _teamService.UpdateAsync(99, new Team { Name = "X" }));
    }

    [Fact]
    public async Task UpdateAsync_DuplicateNewName_ThrowsInvalidOperationException()
    {
        var existing = new Team { Id = 1, Name = "Team A" };
        var conflicting = new Team { Id = 2, Name = "Team B" };
        _teamRepositoryMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _teamRepositoryMock.Setup(r => r.GetByNameAsync("Team B")).ReturnsAsync(conflicting);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _teamService.UpdateAsync(1, new Team { Name = "Team B" }));
    }

    // ─── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingTeam_DeletesSuccessfully()
    {
        _teamRepositoryMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

        await _teamService.DeleteAsync(1);

        _teamRepositoryMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTeam_ThrowsKeyNotFoundException()
    {
        _teamRepositoryMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _teamService.DeleteAsync(99));
    }
}