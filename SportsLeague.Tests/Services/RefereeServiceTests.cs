using Microsoft.Extensions.Logging;
using Moq;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Services;
using Xunit;

namespace SportsLeague.Tests.Services;

/// <summary>
/// Pruebas unitarias para RefereeService.
/// Cubre el checklist de Fase 3 – sección 5 (IRefereeService).
/// </summary>
public class RefereeServiceTests
{
    private readonly Mock<IRefereeRepository> _refereeRepoMock;
    private readonly Mock<ILogger<RefereeService>> _loggerMock;
    private readonly RefereeService _refereeService;

    public RefereeServiceTests()
    {
        _refereeRepoMock = new Mock<IRefereeRepository>();
        _loggerMock = new Mock<ILogger<RefereeService>>();
        _refereeService = new RefereeService(_refereeRepoMock.Object, _loggerMock.Object);
    }

    // ─── GetAllAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsAllReferees()
    {
        var referees = new List<Referee>
        {
            new Referee { Id = 1, FirstName = "Carlos", LastName = "Pérez", Nationality = "Ecuatoriano" },
            new Referee { Id = 2, FirstName = "Luis", LastName = "López", Nationality = "Colombiano" }
        };
        _refereeRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(referees);

        var result = await _refereeService.GetAllAsync();

        Assert.Equal(2, result.Count());
    }

    // ─── GetByIdAsync ─────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsReferee()
    {
        var referee = new Referee
        {
            Id = 1, FirstName = "Carlos", LastName = "Pérez", Nationality = "Ecuatoriano"
        };
        _refereeRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(referee);

        var result = await _refereeService.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Carlos", result!.FirstName);
        Assert.Equal("Ecuatoriano", result.Nationality);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingId_ReturnsNull()
    {
        _refereeRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Referee?)null);

        var result = await _refereeService.GetByIdAsync(99);

        Assert.Null(result);
    }

    // ─── CreateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_ValidReferee_CreatesSuccessfully()
    {
        // Fase 3 – checklist: POST /api/Referee → 201
        var referee = new Referee
        {
            FirstName = "Ana", LastName = "García", Nationality = "Peruana"
        };
        _refereeRepoMock.Setup(r => r.CreateAsync(referee)).ReturnsAsync(referee);

        var result = await _refereeService.CreateAsync(referee);

        Assert.Equal("Ana", result.FirstName);
        Assert.Equal("Peruana", result.Nationality);
        _refereeRepoMock.Verify(r => r.CreateAsync(referee), Times.Once);
    }

    // ─── UpdateAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_ExistingReferee_UpdatesSuccessfully()
    {
        var existing = new Referee { Id = 1, FirstName = "Carlos", LastName = "Pérez", Nationality = "Ecuatoriano" };
        var updated = new Referee { FirstName = "Carlos", LastName = "Pérez", Nationality = "Argentino" };
        _refereeRepoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

        await _refereeService.UpdateAsync(1, updated);

        Assert.Equal("Argentino", existing.Nationality);
        _refereeRepoMock.Verify(r => r.UpdateAsync(existing), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingReferee_ThrowsKeyNotFoundException()
    {
        _refereeRepoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Referee?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _refereeService.UpdateAsync(99, new Referee()));
    }

    // ─── DeleteAsync ──────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ExistingReferee_DeletesSuccessfully()
    {
        _refereeRepoMock.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);

        await _refereeService.DeleteAsync(1);

        _refereeRepoMock.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingReferee_ThrowsKeyNotFoundException()
    {
        _refereeRepoMock.Setup(r => r.ExistsAsync(99)).ReturnsAsync(false);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => _refereeService.DeleteAsync(99));
    }
}
