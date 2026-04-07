using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using Xunit;

namespace SportsLeague.Tests.Domain;

/// <summary>
/// Pruebas estructurales del dominio.
/// Verifica enums, propiedades de entidades y herencia de AuditBase.
/// Cubre checklist Fase 2 (secciones 1, 2, 3) y Fase 3 (secciones 1, 2).
/// </summary>
public class DomainStructureTests
{
    // ─── Fase 2, Sección 1: Enum PlayerPosition ────────────────────────────────

    [Fact]
    public void PlayerPosition_GoalkeeperHasValue0()
    {
        Assert.Equal(0, (int)PlayerPosition.Goalkeeper);
    }

    [Fact]
    public void PlayerPosition_DefenderHasValue1()
    {
        Assert.Equal(1, (int)PlayerPosition.Defender);
    }

    [Fact]
    public void PlayerPosition_MidfielderHasValue2()
    {
        Assert.Equal(2, (int)PlayerPosition.Midfielder);
    }

    [Fact]
    public void PlayerPosition_ForwardHasValue3()
    {
        Assert.Equal(3, (int)PlayerPosition.Forward);
    }

    [Fact]
    public void PlayerPosition_EnumHasExactlyFourValues()
    {
        var values = Enum.GetValues<PlayerPosition>();
        Assert.Equal(4, values.Length);
    }

    // ─── Fase 3, Sección 1: Enum TournamentStatus ─────────────────────────────

    [Fact]
    public void TournamentStatus_PendingHasValue0()
    {
        Assert.Equal(0, (int)TournamentStatus.Pending);
    }

    [Fact]
    public void TournamentStatus_InProgressHasValue1()
    {
        Assert.Equal(1, (int)TournamentStatus.InProgress);
    }

    [Fact]
    public void TournamentStatus_FinishedHasValue2()
    {
        Assert.Equal(2, (int)TournamentStatus.Finished);
    }

    [Fact]
    public void TournamentStatus_EnumHasExactlyThreeValues()
    {
        var values = Enum.GetValues<TournamentStatus>();
        Assert.Equal(3, values.Length);
    }

    // ─── Fase 2, Sección 2: Player hereda de AuditBase ────────────────────────

    [Fact]
    public void Player_InheritsFromAuditBase()
    {
        Assert.True(typeof(Player).IsSubclassOf(typeof(AuditBase)));
    }

    [Fact]
    public void Player_HasRequiredProperties()
    {
        var type = typeof(Player);
        Assert.NotNull(type.GetProperty("FirstName"));
        Assert.NotNull(type.GetProperty("LastName"));
        Assert.NotNull(type.GetProperty("BirthDate"));
        Assert.NotNull(type.GetProperty("Number"));
        Assert.NotNull(type.GetProperty("Position"));
        Assert.NotNull(type.GetProperty("TeamId"));
        Assert.NotNull(type.GetProperty("Team"));
    }

    [Fact]
    public void Player_PositionPropertyIsPlayerPositionEnum()
    {
        var prop = typeof(Player).GetProperty("Position");
        Assert.NotNull(prop);
        Assert.Equal(typeof(PlayerPosition), prop!.PropertyType);
    }

    [Fact]
    public void Player_TeamIdIsInt()
    {
        var prop = typeof(Player).GetProperty("TeamId");
        Assert.NotNull(prop);
        Assert.Equal(typeof(int), prop!.PropertyType);
    }

    // ─── Fase 2, Sección 3: Team tiene ICollection<Player> ────────────────────

    [Fact]
    public void Team_HasPlayersNavigationProperty()
    {
        var prop = typeof(Team).GetProperty("Players");
        Assert.NotNull(prop);
        Assert.True(typeof(ICollection<Player>).IsAssignableFrom(prop!.PropertyType));
    }

    [Fact]
    public void Team_HasTournamentTeamsNavigationProperty()
    {
        var prop = typeof(Team).GetProperty("TournamentTeams");
        Assert.NotNull(prop);
        Assert.True(typeof(ICollection<TournamentTeam>).IsAssignableFrom(prop!.PropertyType));
    }

    [Fact]
    public void Team_InheritsFromAuditBase()
    {
        Assert.True(typeof(Team).IsSubclassOf(typeof(AuditBase)));
    }

    // ─── Fase 3, Sección 2: Referee ───────────────────────────────────────────

    [Fact]
    public void Referee_InheritsFromAuditBase()
    {
        Assert.True(typeof(Referee).IsSubclassOf(typeof(AuditBase)));
    }

    [Fact]
    public void Referee_HasRequiredProperties()
    {
        var type = typeof(Referee);
        Assert.NotNull(type.GetProperty("FirstName"));
        Assert.NotNull(type.GetProperty("LastName"));
        Assert.NotNull(type.GetProperty("Nationality"));
    }

    // ─── Fase 3, Sección 2: Tournament ────────────────────────────────────────

    [Fact]
    public void Tournament_InheritsFromAuditBase()
    {
        Assert.True(typeof(Tournament).IsSubclassOf(typeof(AuditBase)));
    }

    [Fact]
    public void Tournament_HasRequiredProperties()
    {
        var type = typeof(Tournament);
        Assert.NotNull(type.GetProperty("Name"));
        Assert.NotNull(type.GetProperty("Season"));
        Assert.NotNull(type.GetProperty("StartDate"));
        Assert.NotNull(type.GetProperty("EndDate"));
        Assert.NotNull(type.GetProperty("Status"));
        Assert.NotNull(type.GetProperty("TournamentTeams"));
    }

    [Fact]
    public void Tournament_StatusPropertyIsTournamentStatusEnum()
    {
        var prop = typeof(Tournament).GetProperty("Status");
        Assert.NotNull(prop);
        Assert.Equal(typeof(TournamentStatus), prop!.PropertyType);
    }

    [Fact]
    public void Tournament_TournamentTeamsIsICollection()
    {
        var prop = typeof(Tournament).GetProperty("TournamentTeams");
        Assert.NotNull(prop);
        Assert.True(typeof(ICollection<TournamentTeam>).IsAssignableFrom(prop!.PropertyType));
    }

    [Fact]
    public void Tournament_DefaultStatusIsPending()
    {
        var tournament = new Tournament();
        Assert.Equal(TournamentStatus.Pending, tournament.Status);
    }

    // ─── Fase 3, Sección 2: TournamentTeam ────────────────────────────────────

    [Fact]
    public void TournamentTeam_InheritsFromAuditBase()
    {
        Assert.True(typeof(TournamentTeam).IsSubclassOf(typeof(AuditBase)));
    }

    [Fact]
    public void TournamentTeam_HasRequiredProperties()
    {
        var type = typeof(TournamentTeam);
        Assert.NotNull(type.GetProperty("TournamentId"));
        Assert.NotNull(type.GetProperty("TeamId"));
        Assert.NotNull(type.GetProperty("RegisteredAt"));
        Assert.NotNull(type.GetProperty("Tournament"));
        Assert.NotNull(type.GetProperty("Team"));
    }

    [Fact]
    public void TournamentTeam_TournamentIdIsInt()
    {
        var prop = typeof(TournamentTeam).GetProperty("TournamentId");
        Assert.NotNull(prop);
        Assert.Equal(typeof(int), prop!.PropertyType);
    }

    [Fact]
    public void TournamentTeam_TeamIdIsInt()
    {
        var prop = typeof(TournamentTeam).GetProperty("TeamId");
        Assert.NotNull(prop);
        Assert.Equal(typeof(int), prop!.PropertyType);
    }

    // ─── AuditBase ────────────────────────────────────────────────────────────

    [Fact]
    public void AuditBase_HasIdCreatedAtUpdatedAt()
    {
        var type = typeof(AuditBase);
        Assert.NotNull(type.GetProperty("Id"));
        Assert.NotNull(type.GetProperty("CreatedAt"));
        Assert.NotNull(type.GetProperty("UpdatedAt"));
    }

    [Fact]
    public void AuditBase_UpdatedAtIsNullableDateTime()
    {
        var prop = typeof(AuditBase).GetProperty("UpdatedAt");
        Assert.NotNull(prop);
        Assert.Equal(typeof(DateTime?), prop!.PropertyType);
    }
}
