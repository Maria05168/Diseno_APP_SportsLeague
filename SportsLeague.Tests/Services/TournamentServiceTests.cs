using Microsoft.Extensions.Logging;
using Moq;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Services;
using Xunit;

namespace SportsLeague.Tests.Services;

/// <summary>
/// Pruebas unitarias para TournamentService.
/// Cubre el checklist de Fase 3 – secciones 5, 6, 7.
/// </summary>
public class TournamentServiceTests
{
    private readonly Mock<ITournamentRepository> _tournamentRepoMock;
    private readonly Mock<ITournamentTeamRepository> _tournamentTeamRepoMock;
    private readonly Mock<ITeamRepository> _teamRepoMock;
    private readonly Mock<ILogger<TournamentService>> _loggerMock;
    private readonly TournamentService _tournamentService;

    public TournamentServiceTests()
    {
        _tournamentRepoMock = new Mock<ITournamentRepository>();
        _tournamentTeamRepoMock = new Mock<ITournamentTeamRepository>();
        _teamRepoMock = new Mock<ITeamRepository>();
        _loggerMock = new Mock<ILogger<TournamentService>>();
        _tournamentService = new TournamentService(
            _tournamentRepoMock.Object,
            _tournamentTeamRepoMock.Object,
            _teamRepoMock.Object,
            _loggerMock.Object);
    }

    // ─── Helpers ──────────────────────────────────────────────────────────────

    private static Tournament MakeTournament(int id, TournamentStatus status = TournamentStatus.Pending)
        => new Tournament
        {
            Id = id,
            Name = $"Torneo {id}",
            Season = "2026",
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31),
            Status = status,
            TournamentTeams = new List<TournamentTeam>()
        };

    // ─── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidDates_CreatesWithPendingStatus()
    {
        // Fase 3 – checklist: POST /api/Tournament → 201
        var tournament = MakeTournament(0);
        _tournamentRepoMock.Setup(r => r.CreateAsync(It.IsAny<Tournament>())).ReturnsAsync(tournament);

        var result = await _tournamentService.CreateAsync(tournament);

        Assert.Equal(TournamentStatus.Pending, result.Status);
        _tournamentRepoMock.Verify(r => r.CreateAsync(tournament), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_EndDateBeforeStartDate_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: POST con EndDate < StartDate → 400
        var tournament = new Tournament
        {
            Name = "Torneo Inválido",
            Season = "2026",
            StartDate = new DateTime(2026, 12, 31),
            EndDate = new DateTime(2026, 1, 1)
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.CreateAsync(tournament));
    }

    [Fact]
    public async Task CreateAsync_EndDateEqualToStartDate_ThrowsInvalidOperationException()
    {
        var sameDate = new DateTime(2026, 6, 1);
        var tournament = new Tournament
        {
            Name = "Torneo Fechas Iguales",
            Season = "2026",
            StartDate = sameDate,
            EndDate = sameDate
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.CreateAsync(tournament));
    }

    [Fact]
    public async Task CreateAsync_AlwaysForcesStatusPending()
    {
        // Incluso si el cliente envía InProgress, el servicio fuerza Pending
        var tournament = MakeTournament(0, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.CreateAsync(It.IsAny<Tournament>())).ReturnsAsync(tournament);

        var result = await _tournamentService.CreateAsync(tournament);

        Assert.Equal(TournamentStatus.Pending, tournament.Status);
    }

    // ─── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_PendingTournament_UpdatesSuccessfully()
    {
        var existing = MakeTournament(1, TournamentStatus.Pending);
        var updated = new Tournament
        {
            Name = "Torneo Actualizado",
            Season = "2026-B",
            StartDate = new DateTime(2026, 2, 1),
            EndDate = new DateTime(2026, 11, 1)
        };
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await _tournamentService.UpdateAsync(1, updated);

        Assert.Equal("Torneo Actualizado", existing.Name);
        _tournamentRepoMock.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_FinishedTournament_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: PUT torneo Finished → 409
        var existing = MakeTournament(1, TournamentStatus.Finished);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.UpdateAsync(1, MakeTournament(0)));
    }

    [Fact]
    public async Task UpdateAsync_InProgressTournament_ThrowsInvalidOperationException()
    {
        var existing = MakeTournament(1, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.UpdateAsync(1, MakeTournament(0)));
    }

    [Fact]
    public async Task UpdateAsync_NonExistingTournament_ThrowsKeyNotFoundException()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.UpdateAsync(99, MakeTournament(0)));
    }

    // ─── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_PendingTournament_DeletesSuccessfully()
    {
        var existing = MakeTournament(1, TournamentStatus.Pending);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await _tournamentService.DeleteAsync(1);

        _tournamentRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_FinishedTournament_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: DELETE torneo Finished → 409
        var existing = MakeTournament(1, TournamentStatus.Finished);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_InProgressTournament_ThrowsInvalidOperationException()
    {
        var existing = MakeTournament(1, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_NonExistingTournament_ThrowsKeyNotFoundException()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.DeleteAsync(99));
    }

    // ─── UpdateStatusAsync – Máquina de Estados ───────────────────────────────

    [Fact]
    public async Task UpdateStatusAsync_PendingToInProgress_Allowed()
    {
        // Fase 3 – checklist: Pending → InProgress permitido
        var tournament = MakeTournament(1, TournamentStatus.Pending);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await _tournamentService.UpdateStatusAsync(1, TournamentStatus.InProgress);

        Assert.Equal(TournamentStatus.InProgress, tournament.Status);
        _tournamentRepoMock.Verify(r => r.UpdateAsync(tournament), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_InProgressToFinished_Allowed()
    {
        // Fase 3 – checklist: InProgress → Finished permitido
        var tournament = MakeTournament(1, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await _tournamentService.UpdateStatusAsync(1, TournamentStatus.Finished);

        Assert.Equal(TournamentStatus.Finished, tournament.Status);
        _tournamentRepoMock.Verify(r => r.UpdateAsync(tournament), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_FinishedToPending_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: Finished → Pending NO permitido
        var tournament = MakeTournament(1, TournamentStatus.Finished);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.UpdateStatusAsync(1, TournamentStatus.Pending));
    }

    [Fact]
    public async Task UpdateStatusAsync_InProgressToPending_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: InProgress → Pending NO permitido
        var tournament = MakeTournament(1, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.UpdateStatusAsync(1, TournamentStatus.Pending));
    }

    [Fact]
    public async Task UpdateStatusAsync_PendingToFinished_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: Pending → Finished NO permitido
        var tournament = MakeTournament(1, TournamentStatus.Pending);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.UpdateStatusAsync(1, TournamentStatus.Finished));
    }

    [Fact]
    public async Task UpdateStatusAsync_NonExistingTournament_ThrowsKeyNotFoundException()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.UpdateStatusAsync(99, TournamentStatus.InProgress));
    }

    // ─── RegisterTeamAsync ────────────────────────────────────────────────────

    [Fact]
    public async Task RegisterTeamAsync_ValidPendingTournament_RegistersTeam()
    {
        // Fase 3 – checklist: POST /api/Tournament/{id}/teams → 200
        var tournament = MakeTournament(1, TournamentStatus.Pending);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);
        _teamRepoMock.Setup(r => r.ExistsAsync(5)).ReturnsAsync(true);
        _tournamentTeamRepoMock
            .Setup(r => r.GetByTournamentAndTeamAsync(1, 5))
            .ReturnsAsync((TournamentTeam?)null);

        await _tournamentService.RegisterTeamAsync(1, 5);

        _tournamentTeamRepoMock.Verify(
            r => r.CreateAsync(It.Is<TournamentTeam>(tt => tt.TournamentId == 1 && tt.TeamId == 5)),
            Times.Once);
    }

    [Fact]
    public async Task RegisterTeamAsync_InProgressTournament_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: No inscribir equipos si torneo no está Pending
        var tournament = MakeTournament(1, TournamentStatus.InProgress);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.RegisterTeamAsync(1, 5));
    }

    [Fact]
    public async Task RegisterTeamAsync_FinishedTournament_ThrowsInvalidOperationException()
    {
        var tournament = MakeTournament(1, TournamentStatus.Finished);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.RegisterTeamAsync(1, 5));
    }

    [Fact]
    public async Task RegisterTeamAsync_NonExistingTeam_ThrowsKeyNotFoundException()
    {
        // Fase 3 – checklist: POST teamId inexistente → 404
        var tournament = MakeTournament(1, TournamentStatus.Pending);
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);
        _teamRepoMock.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.RegisterTeamAsync(1, 999));
    }

    [Fact]
    public async Task RegisterTeamAsync_DuplicateTeam_ThrowsInvalidOperationException()
    {
        // Fase 3 – checklist: POST equipo duplicado → 409
        var tournament = MakeTournament(1, TournamentStatus.Pending);
        var existingReg = new TournamentTeam { TournamentId = 1, TeamId = 5 };
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);
        _teamRepoMock.Setup(r => r.ExistsAsync(5)).ReturnsAsync(true);
        _tournamentTeamRepoMock
            .Setup(r => r.GetByTournamentAndTeamAsync(1, 5))
            .ReturnsAsync(existingReg);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _tournamentService.RegisterTeamAsync(1, 5));
    }

    [Fact]
    public async Task RegisterTeamAsync_NonExistingTournament_ThrowsKeyNotFoundException()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.RegisterTeamAsync(99, 5));
    }

    // ─── GetTeamsByTournamentAsync ─────────────────────────────────────────────

    [Fact]
    public async Task GetTeamsByTournamentAsync_ExistingTournament_ReturnsTeams()
    {
        // Fase 3 – checklist: GET /api/Tournament/{id}/teams → 200
        var tournament = MakeTournament(1);
        var team1 = new Team { Id = 1, Name = "Team A" };
        var team2 = new Team { Id = 2, Name = "Team B" };
        var tournamentTeams = new List<TournamentTeam>
        {
            new TournamentTeam { TournamentId = 1, TeamId = 1, Team = team1 },
            new TournamentTeam { TournamentId = 1, TeamId = 2, Team = team2 }
        };
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(tournament);
        _tournamentTeamRepoMock.Setup(r => r.GetByTournamentAsync(1)).ReturnsAsync(tournamentTeams);

        var result = await _tournamentService.GetTeamsByTournamentAsync(1);

        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetTeamsByTournamentAsync_NonExistingTournament_ThrowsKeyNotFoundException()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Tournament?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _tournamentService.GetTeamsByTournamentAsync(99));
    }

    // ─── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingTournament_ReturnsTournamentWithTeamsCount()
    {
        // Fase 3 – checklist: GET /api/Tournament/{id} → incluye TeamsCount
        var tournament = new Tournament
        {
            Id = 1, Name = "Liga 2026", Season = "2026",
            StartDate = new DateTime(2026, 1, 1), EndDate = new DateTime(2026, 12, 31),
            Status = TournamentStatus.Pending,
            TournamentTeams = new List<TournamentTeam>
            {
                new TournamentTeam { TeamId = 1 },
                new TournamentTeam { TeamId = 2 }
            }
        };
        _tournamentRepoMock.Setup(r => r.GetByIdWithTeamsAsync(1)).ReturnsAsync(tournament);

        var result = await _tournamentService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(2, result!.TournamentTeams.Count);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingTournament_ReturnsNull()
    {
        _tournamentRepoMock.Setup(r => r.GetByIdWithTeamsAsync(99)).ReturnsAsync((Tournament?)null);

        var result = await _tournamentService.GetByIdAsync(99);

        Assert.Null(result);
    }
}
