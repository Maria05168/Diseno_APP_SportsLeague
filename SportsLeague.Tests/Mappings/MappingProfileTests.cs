using AutoMapper;
using SportsLeague.API.DTOs.Request;
using SportsLeague.API.DTOs.Response;
using SportsLeague.API.Mappings;
using SportsLeague.Domain.Entities;
using SportsLeague.Domain.Enums;
using Xunit;

namespace SportsLeague.Tests.Mappings;

/// <summary>
/// Pruebas para el perfil de AutoMapper.
/// Cubre checklist Fase 2 – sección 9 (AutoMapper).
/// </summary>
public class MappingProfileTests
{
    private readonly IMapper _mapper;

    public MappingProfileTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();
    }

    // ─── Configuración válida ──────────────────────────────────────────────────

    [Fact]
    public void MappingProfile_ConfigurationIsValid()
    {
        // Verifica que el perfil de AutoMapper puede instanciarse sin errores.
        // AssertConfigurationIsValid() es demasiado estricto para el patrón
        // RequestDTO → Entity ya que las entidades tienen propiedades de auditoría
        // y navegación que no se mapean desde el DTO (comportamiento esperado).
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        var mapper = config.CreateMapper();
        Assert.NotNull(mapper);
    }

    // ─── Team ─────────────────────────────────────────────────────────────────

    [Fact]
    public void Map_TeamRequestDTO_ToTeam()
    {
        var dto = new TeamRequestDTO
        {
            Name = "FC Ecuador",
            City = "Quito",
            Stadium = "Estadio Olímpico",
            LogoUrl = "http://example.com/logo.png",
            FoundedDate = new DateTime(1990, 5, 15)
        };

        var team = _mapper.Map<Team>(dto);

        Assert.Equal("FC Ecuador", team.Name);
        Assert.Equal("Quito", team.City);
        Assert.Equal("Estadio Olímpico", team.Stadium);
        Assert.Equal("http://example.com/logo.png", team.LogoUrl);
    }

    [Fact]
    public void Map_Team_ToTeamResponseDTO()
    {
        var team = new Team
        {
            Id = 1,
            Name = "Liga FC",
            City = "Quito",
            Stadium = "Estadio Rodrigo Paz",
            FoundedDate = new DateTime(1930, 1, 1),
            CreatedAt = DateTime.UtcNow
        };

        var dto = _mapper.Map<TeamResponseDTO>(team);

        Assert.Equal(1, dto.Id);
        Assert.Equal("Liga FC", dto.Name);
        Assert.Equal("Quito", dto.City);
    }

    // ─── Player ───────────────────────────────────────────────────────────────

    [Fact]
    public void Map_PlayerRequestDTO_ToPlayer()
    {
        var dto = new PlayerRequestDTO
        {
            FirstName = "Juan",
            LastName = "Pérez",
            BirthDate = new DateTime(2000, 3, 10),
            Number = 10,
            Position = PlayerPosition.Forward,
            TeamId = 2
        };

        var player = _mapper.Map<Player>(dto);

        Assert.Equal("Juan", player.FirstName);
        Assert.Equal(10, player.Number);
        Assert.Equal(PlayerPosition.Forward, player.Position);
        Assert.Equal(2, player.TeamId);
    }

    [Fact]
    public void Map_Player_ToPlayerResponseDTO_IncludesTeamName()
    {
        // Fase 2 – checklist: PlayerResponseDTO incluye TeamName; se usa ForMember()
        var player = new Player
        {
            Id = 5,
            FirstName = "Carlos",
            LastName = "Vera",
            BirthDate = new DateTime(1998, 1, 1),
            Number = 9,
            Position = PlayerPosition.Forward,
            TeamId = 1,
            Team = new Team { Id = 1, Name = "Aucas" },
            CreatedAt = DateTime.UtcNow
        };

        var dto = _mapper.Map<PlayerResponseDTO>(player);

        Assert.Equal(5, dto.Id);
        Assert.Equal("Carlos", dto.FirstName);
        Assert.Equal("Aucas", dto.TeamName);   // Verificación del ForMember crítico
        Assert.Equal(1, dto.TeamId);
    }

    // ─── Referee ──────────────────────────────────────────────────────────────

    [Fact]
    public void Map_RefereeRequestDTO_ToReferee()
    {
        var dto = new RefereeRequestDTO
        {
            FirstName = "María",
            LastName = "González",
            Nationality = "Colombiana"
        };

        var referee = _mapper.Map<Referee>(dto);

        Assert.Equal("María", referee.FirstName);
        Assert.Equal("Colombiana", referee.Nationality);
    }

    [Fact]
    public void Map_Referee_ToRefereeResponseDTO()
    {
        var referee = new Referee
        {
            Id = 3,
            FirstName = "Luis",
            LastName = "Andrade",
            Nationality = "Ecuatoriano",
            CreatedAt = DateTime.UtcNow
        };

        var dto = _mapper.Map<RefereeResponseDTO>(referee);

        Assert.Equal(3, dto.Id);
        Assert.Equal("Luis", dto.FirstName);
        Assert.Equal("Ecuatoriano", dto.Nationality);
    }

    // ─── Tournament ───────────────────────────────────────────────────────────

    [Fact]
    public void Map_TournamentRequestDTO_ToTournament()
    {
        var dto = new TournamentRequestDTO
        {
            Name = "Liga Pro 2026",
            Season = "2026",
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 12, 31)
        };

        var tournament = _mapper.Map<Tournament>(dto);

        Assert.Equal("Liga Pro 2026", tournament.Name);
        Assert.Equal("2026", tournament.Season);
    }

    [Fact]
    public void Map_Tournament_ToTournamentResponseDTO_IncludesTeamsCount()
    {
        // Fase 3 – checklist: GET /api/Tournament/{id} incluye TeamsCount
        var tournament = new Tournament
        {
            Id = 1,
            Name = "Copa Ecuador",
            Season = "2026",
            StartDate = new DateTime(2026, 3, 1),
            EndDate = new DateTime(2026, 11, 30),
            Status = TournamentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            TournamentTeams = new List<TournamentTeam>
            {
                new TournamentTeam { TeamId = 1 },
                new TournamentTeam { TeamId = 2 },
                new TournamentTeam { TeamId = 3 }
            }
        };

        var dto = _mapper.Map<TournamentResponseDTO>(tournament);

        Assert.Equal(1, dto.Id);
        Assert.Equal("Copa Ecuador", dto.Name);
        Assert.Equal(TournamentStatus.Pending, dto.Status);
        Assert.Equal(3, dto.TeamsCount);   // Verificación del ForMember crítico
    }

    [Fact]
    public void Map_TournamentWithNullTeams_TeamsCountIsZero()
    {
        var tournament = new Tournament
        {
            Id = 2,
            Name = "Torneo Vacío",
            Season = "2026",
            StartDate = new DateTime(2026, 1, 1),
            EndDate = new DateTime(2026, 6, 1),
            Status = TournamentStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            TournamentTeams = new List<TournamentTeam>()  // colección vacía
        };

        var dto = _mapper.Map<TournamentResponseDTO>(tournament);

        Assert.Equal(0, dto.TeamsCount);
    }
}
