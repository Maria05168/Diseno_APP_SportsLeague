using Microsoft.Extensions.Logging;
using Moq;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Services;
using Xunit;

namespace SportsLeague.Tests.Services;

/// <summary>
/// Pruebas unitarias para PlayerService.
/// Cubre el checklist de Fase 2 – secciones 6, 7.
/// </summary>
public class PlayerServiceTests
{
    private readonly Mock<IPlayerRepository> _playerRepoMock;
    private readonly Mock<ITeamRepository> _teamRepoMock;
    private readonly Mock<ILogger<PlayerService>> _loggerMock;
    private readonly PlayerService _playerService;

    public PlayerServiceTests()
    {
        _playerRepoMock = new Mock<IPlayerRepository>();
        _teamRepoMock = new Mock<ITeamRepository>();
        _loggerMock = new Mock<ILogger<PlayerService>>();
        _playerService = new PlayerService(
            _playerRepoMock.Object,
            _teamRepoMock.Object,
            _loggerMock.Object);
    }

    // ─── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsPlayersWithTeam()
    {
        var players = new List<Player>
        {
            new Player { Id = 1, FirstName = "Juan", TeamId = 1, Team = new Team { Name = "FC Quito" } },
            new Player { Id = 2, FirstName = "Pedro", TeamId = 1, Team = new Team { Name = "FC Quito" } }
        };
        _playerRepoMock.Setup(r => r.GetAllWithTeamAsync()).ReturnsAsync(players);

        var result = await _playerService.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    // ─── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingPlayer_ReturnsPlayerWithTeam()
    {
        var player = new Player
        {
            Id = 1, FirstName = "Carlos",
            TeamId = 1, Team = new Team { Name = "Liga FC" }
        };
        _playerRepoMock.Setup(r => r.GetByIdWithTeamAsync(1)).ReturnsAsync(player);

        var result = await _playerService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Carlos", result!.FirstName);
        Assert.Equal("Liga FC", result.Team.Name);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingPlayer_ReturnsNull()
    {
        _playerRepoMock.Setup(r => r.GetByIdWithTeamAsync(99)).ReturnsAsync((Player?)null);

        var result = await _playerService.GetByIdAsync(99);

        Assert.Null(result);
    }

    // ─── GetByTeamAsync ───────────────────────────────────────────────────────

    [Fact]
    public async Task GetByTeamAsync_ExistingTeam_ReturnsPlayers()
    {
        _teamRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        var players = new List<Player>
        {
            new Player { Id = 1, TeamId = 1 },
            new Player { Id = 2, TeamId = 1 }
        };
        _playerRepoMock.Setup(r => r.GetByTeamAsync(1)).ReturnsAsync(players);

        var result = await _playerService.GetByTeamAsync(1);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByTeamAsync_NonExistingTeam_ThrowsKeyNotFoundException()
    {
        // Fase 2 – checklist: GET /api/Player/team/999 → 404
        _teamRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _playerService.GetByTeamAsync(999));
    }

    // ─── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidPlayer_CreatesSuccessfully()
    {
        // Fase 2 – checklist: POST /api/Player → 201
        var player = new Player
        {
            FirstName = "Luis", LastName = "Torres",
            Number = 10, Position = PlayerPosition.Forward,
            TeamId = 1
        };
        _teamRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _playerRepoMock.Setup(r => r.GetByTeamAndNumberAsync(1, 10)).ReturnsAsync((Player?)null);
        _playerRepoMock.Setup(r => r.CreateAsync(player)).ReturnsAsync(player);

        var result = await _playerService.CreateAsync(player);

        Assert.Equal("Luis", result.FirstName);
        _playerRepoMock.Verify(r => r.CreateAsync(player), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_NonExistingTeam_ThrowsKeyNotFoundException()
    {
        // Fase 2 – checklist: POST con teamId inexistente → 404
        var player = new Player { TeamId = 999, Number = 5 };
        _teamRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _playerService.CreateAsync(player));
    }

    [Fact]
    public async Task CreateAsync_DuplicateNumberSameTeam_ThrowsInvalidOperationException()
    {
        // Fase 2 – checklist: POST con número duplicado mismo equipo → 409
        var existingPlayer = new Player { Id = 1, TeamId = 1, Number = 10 };
        var newPlayer = new Player { TeamId = 1, Number = 10 };
        _teamRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _playerRepoMock.Setup(r => r.GetByTeamAndNumberAsync(1, 10)).ReturnsAsync(existingPlayer);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _playerService.CreateAsync(newPlayer));
    }

    [Fact]
    public async Task CreateAsync_SameNumberDifferentTeam_CreatesSuccessfully()
    {
        // Fase 2 – checklist: POST con mismo número en otro equipo → 201
        var player = new Player { TeamId = 2, Number = 10 };
        _teamRepoMock.Setup(r => r.ExistsAsync(2)).ReturnsAsync(true);
        _playerRepoMock.Setup(r => r.GetByTeamAndNumberAsync(2, 10)).ReturnsAsync((Player?)null);
        _playerRepoMock.Setup(r => r.CreateAsync(player)).ReturnsAsync(player);

        var result = await _playerService.CreateAsync(player);

        Assert.NotNull(result);
        _playerRepoMock.Verify(r => r.CreateAsync(player), Times.Once);
    }

    // ─── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ValidData_UpdatesSuccessfully()
    {
        // Fase 2 – checklist: PUT /api/Player/1 → 204
        var existing = new Player { Id = 1, TeamId = 1, Number = 5, Position = PlayerPosition.Defender };
        var updated = new Player { TeamId = 1, Number = 5, Position = PlayerPosition.Midfielder,
                                   FirstName = "Updated", LastName = "Name", BirthDate = DateTime.UtcNow };
        _playerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _teamRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

        await _playerService.UpdateAsync(1, updated);

        Assert.Equal("Updated", existing.FirstName);
        _playerRepoMock.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingPlayer_ThrowsKeyNotFoundException()
    {
        _playerRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Player?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _playerService.UpdateAsync(99, new Player { TeamId = 1, Number = 10 }));
    }

    [Fact]
    public async Task UpdateAsync_NumberConflictWithAnotherPlayer_ThrowsInvalidOperationException()
    {
        var existing = new Player { Id = 1, TeamId = 1, Number = 5 };
        var conflicting = new Player { Id = 3, TeamId = 1, Number = 7 };
        var updated = new Player { TeamId = 1, Number = 7 };
        _playerRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);
        _teamRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _playerRepoMock.Setup(r => r.GetByTeamAndNumberAsync(1, 7)).ReturnsAsync(conflicting);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _playerService.UpdateAsync(1, updated));
    }

    // ─── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingPlayer_DeletesSuccessfully()
    {
        // Fase 2 – checklist: DELETE /api/Player/1 → 204
        _playerRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

        await _playerService.DeleteAsync(1);

        _playerRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingPlayer_ThrowsKeyNotFoundException()
    {
        _playerRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _playerService.DeleteAsync(99));
    }
}
