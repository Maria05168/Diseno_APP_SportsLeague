using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using SportsLeague.Domain.Interfaces.Repositories;
using SportsLeague.Domain.Interfaces.Services;
using Xunit;

namespace SportsLeague.Tests.Domain;

/// <summary>
/// Verifica que las interfaces de repositorios y servicios existen
/// y declaran los métodos requeridos por el checklist.
/// Cubre Fase 2 (sección 6) y Fase 3 (secciones 4, 5).
/// </summary>
public class InterfaceContractTests
{
    // ─── Fase 2, Sección 6: IPlayerRepository ─────────────────────────────────

    [Fact]
    public void IPlayerRepository_ExistsAndImplementsGeneric()
    {
        var type = typeof(IPlayerRepository);
        Assert.True(type.IsInterface);
        Assert.True(typeof(IGenericRepository<Player>).IsAssignableFrom(type));
    }

    [Fact]
    public void IPlayerRepository_HasGetByTeamAsync()
    {
        var method = typeof(IPlayerRepository).GetMethod("GetByTeamAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void IPlayerRepository_HasGetByTeamAndNumberAsync()
    {
        var method = typeof(IPlayerRepository).GetMethod("GetByTeamAndNumberAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void IPlayerRepository_HasGetAllWithTeamAsync()
    {
        var method = typeof(IPlayerRepository).GetMethod("GetAllWithTeamAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void IPlayerRepository_HasGetByIdWithTeamAsync()
    {
        var method = typeof(IPlayerRepository).GetMethod("GetByIdWithTeamAsync");
        Assert.NotNull(method);
    }

    // ─── Fase 2, Sección 7: IPlayerService ────────────────────────────────────

    [Fact]
    public void IPlayerService_Exists()
    {
        Assert.True(typeof(IPlayerService).IsInterface);
    }

    [Fact]
    public void IPlayerService_HasGetByTeamAsync()
    {
        var method = typeof(IPlayerService).GetMethod("GetByTeamAsync");
        Assert.NotNull(method);
    }

    // ─── Fase 3, Sección 4: IRefereeRepository ────────────────────────────────

    [Fact]
    public void IRefereeRepository_ExistsAndImplementsGeneric()
    {
        var type = typeof(IRefereeRepository);
        Assert.True(type.IsInterface);
        Assert.True(typeof(IGenericRepository<Referee>).IsAssignableFrom(type));
    }

    // ─── Fase 3, Sección 4: ITournamentRepository ─────────────────────────────

    [Fact]
    public void ITournamentRepository_ExistsAndImplementsGeneric()
    {
        var type = typeof(ITournamentRepository);
        Assert.True(type.IsInterface);
        Assert.True(typeof(IGenericRepository<Tournament>).IsAssignableFrom(type));
    }

    [Fact]
    public void ITournamentRepository_HasGetByStatusAsync()
    {
        var method = typeof(ITournamentRepository).GetMethod("GetByStatusAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITournamentRepository_HasGetByIdWithTeamsAsync()
    {
        var method = typeof(ITournamentRepository).GetMethod("GetByIdWithTeamsAsync");
        Assert.NotNull(method);
    }

    // ─── Fase 3, Sección 4: ITournamentTeamRepository ────────────────────────

    [Fact]
    public void ITournamentTeamRepository_ExistsAndImplementsGeneric()
    {
        var type = typeof(ITournamentTeamRepository);
        Assert.True(type.IsInterface);
        Assert.True(typeof(IGenericRepository<TournamentTeam>).IsAssignableFrom(type));
    }

    [Fact]
    public void ITournamentTeamRepository_HasGetByTournamentAndTeamAsync()
    {
        var method = typeof(ITournamentTeamRepository).GetMethod("GetByTournamentAndTeamAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITournamentTeamRepository_HasGetByTournamentAsync()
    {
        var method = typeof(ITournamentTeamRepository).GetMethod("GetByTournamentAsync");
        Assert.NotNull(method);
    }

    // ─── Fase 3, Sección 5: IRefereeService ───────────────────────────────────

    [Fact]
    public void IRefereeService_Exists()
    {
        Assert.True(typeof(IRefereeService).IsInterface);
    }

    [Fact]
    public void IRefereeService_HasCrudMethods()
    {
        var type = typeof(IRefereeService);
        Assert.NotNull(type.GetMethod("GetAllAsync"));
        Assert.NotNull(type.GetMethod("GetByIdAsync"));
        Assert.NotNull(type.GetMethod("CreateAsync"));
        Assert.NotNull(type.GetMethod("UpdateAsync"));
        Assert.NotNull(type.GetMethod("DeleteAsync"));
    }

    // ─── Fase 3, Sección 5: ITournamentService ────────────────────────────────

    [Fact]
    public void ITournamentService_Exists()
    {
        Assert.True(typeof(ITournamentService).IsInterface);
    }

    [Fact]
    public void ITournamentService_HasUpdateStatusAsync()
    {
        var method = typeof(ITournamentService).GetMethod("UpdateStatusAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITournamentService_HasRegisterTeamAsync()
    {
        var method = typeof(ITournamentService).GetMethod("RegisterTeamAsync");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITournamentService_HasGetTeamsByTournamentAsync()
    {
        var method = typeof(ITournamentService).GetMethod("GetTeamsByTournamentAsync");
        Assert.NotNull(method);
    }

    // ─── IGenericRepository métodos base ──────────────────────────────────────

    [Fact]
    public void IGenericRepository_HasAllBaseMethods()
    {
        var type = typeof(IGenericRepository<>);
        var methods = type.GetMethods().Select(m => m.Name).ToList();
        Assert.Contains("GetAllAsync", methods);
        Assert.Contains("GetByIdAsync", methods);
        Assert.Contains("CreateAsync", methods);
        Assert.Contains("UpdateAsync", methods);
        Assert.Contains("DeleteAsync", methods);
        Assert.Contains("ExistsAsync", methods);
    }
}
