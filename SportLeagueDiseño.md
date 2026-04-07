# SportLeague – Documento de Diseño del Sistema

## 1. Visión General

SportLeague es una API REST desarrollada en **.NET 10** siguiendo una arquitectura en capas limpias. Gestiona equipos, jugadores, árbitros y torneos de una liga deportiva.

---

## 2. Arquitectura

```
┌─────────────────────────────────────────────────────────┐
│                    SportsLeague.API                      │
│  Controllers / DTOs (Request+Response) / Mappings        │
│  AutoMapper · Swagger · Program.cs                       │
└───────────────────────┬─────────────────────────────────┘
                        │ interfaces
┌───────────────────────▼─────────────────────────────────┐
│                  SportsLeague.Domain                     │
│  Entities · Enums · Interfaces (Repositories+Services)  │
│  Services (lógica de negocio)                           │
└───────────────────────┬─────────────────────────────────┘
                        │ implementa interfaces
┌───────────────────────▼─────────────────────────────────┐
│               SportsLeague.DataAccess                   │
│  LeagueDbContext (EF Core) · GenericRepository          │
│  Repositories concretos · Migrations                    │
└─────────────────────────────────────────────────────────┘
```

**Patrón**: Repository + Service + DTO (Request/Response)  
**ORM**: Entity Framework Core con SQL Server  
**Mapeo**: AutoMapper (`MappingProfile`)  
**Testing**: xUnit + Moq  

---

## 3. Domain Layer

### 3.1 Entidades

Todas heredan de `AuditBase` que proporciona:

| Propiedad   | Tipo       | Descripción                            |
|-------------|------------|----------------------------------------|
| `Id`        | `int`      | Primary Key autoincremental            |
| `CreatedAt` | `DateTime` | Fecha de creación (UTC, auto-asignada) |
| `UpdatedAt` | `DateTime?`| Fecha de última modificación (nullable)|

#### Team
| Propiedad       | Tipo                      | Restricciones           |
|-----------------|---------------------------|-------------------------|
| `Name`          | `string`                  | Required, MaxLen 100, **unique** |
| `City`          | `string`                  | Required, MaxLen 100    |
| `Stadium`       | `string`                  | MaxLen 150              |
| `LogoUrl`       | `string?`                 | MaxLen 500, nullable    |
| `FoundedDate`   | `DateTime`                | Required                |
| `Players`       | `ICollection<Player>`     | Navigation Property (1:N)|
| `TournamentTeams`| `ICollection<TournamentTeam>`| Navigation Property (N:M)|

#### Player
| Propiedad    | Tipo             | Restricciones                        |
|--------------|------------------|--------------------------------------|
| `FirstName`  | `string`         | Required, MaxLen 80                  |
| `LastName`   | `string`         | Required, MaxLen 80                  |
| `BirthDate`  | `DateTime`       | Required                             |
| `Number`     | `int`            | Required, **único por equipo** (índice compuesto)|
| `Position`   | `PlayerPosition` | Enum, Required                       |
| `TeamId`     | `int`            | FK → Team (Cascade Delete)           |
| `Team`       | `Team`           | Navigation Property                  |

#### Referee
| Propiedad     | Tipo     | Restricciones        |
|---------------|----------|----------------------|
| `FirstName`   | `string` | Required, MaxLen 80  |
| `LastName`    | `string` | Required, MaxLen 80  |
| `Nationality` | `string` | Required, MaxLen 80  |

#### Tournament
| Propiedad        | Tipo                         | Restricciones               |
|------------------|------------------------------|-----------------------------|
| `Name`           | `string`                     | Required, MaxLen 150        |
| `Season`         | `string`                     | Required, MaxLen 20         |
| `StartDate`      | `DateTime`                   | Required                    |
| `EndDate`        | `DateTime`                   | Required, debe ser > StartDate |
| `Status`         | `TournamentStatus`           | Enum, default Pending       |
| `TournamentTeams`| `ICollection<TournamentTeam>`| Navigation Property (N:M)  |

#### TournamentTeam *(tabla pivote N:M)*
| Propiedad      | Tipo         | Restricciones                          |
|----------------|--------------|----------------------------------------|
| `TournamentId` | `int`        | FK → Tournament (Cascade Delete)       |
| `TeamId`       | `int`        | FK → Team (Cascade Delete)             |
| `RegisteredAt` | `DateTime`   | Fecha de inscripción (UTC)             |
| `Tournament`   | `Tournament` | Navigation Property                    |
| `Team`         | `Team`       | Navigation Property                    |

> **Índice único compuesto**: `(TournamentId, TeamId)` — un equipo solo puede estar una vez por torneo.

---

### 3.2 Enums

#### PlayerPosition
```
Goalkeeper = 0
Defender   = 1
Midfielder = 2
Forward    = 3
```

#### TournamentStatus
```
Pending    = 0
InProgress = 1
Finished   = 2
```

---

### 3.3 Interfaces de Repositorios

| Interfaz                  | Extiende                  | Métodos adicionales                                   |
|---------------------------|---------------------------|-------------------------------------------------------|
| `IGenericRepository<T>`   | —                         | GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync, ExistsAsync |
| `ITeamRepository`         | `IGenericRepository<Team>`| `GetByNameAsync`, `GetByCityAsync`                    |
| `IPlayerRepository`       | `IGenericRepository<Player>`| `GetByTeamAsync`, `GetByTeamAndNumberAsync`, `GetAllWithTeamAsync`, `GetByIdWithTeamAsync` |
| `IRefereeRepository`      | `IGenericRepository<Referee>`| `GetByNationalityAsync`                             |
| `ITournamentRepository`   | `IGenericRepository<Tournament>`| `GetByStatusAsync`, `GetByIdWithTeamsAsync`     |
| `ITournamentTeamRepository`| `IGenericRepository<TournamentTeam>`| `GetByTournamentAndTeamAsync`, `GetByTournamentAsync` |

---

### 3.4 Interfaces de Servicios

| Interfaz             | Métodos                                                                              |
|----------------------|--------------------------------------------------------------------------------------|
| `ITeamService`       | GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync                    |
| `IPlayerService`     | GetAllAsync, GetByIdAsync, GetByTeamAsync, CreateAsync, UpdateAsync, DeleteAsync     |
| `IRefereeService`    | GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync                    |
| `ITournamentService` | GetAllAsync, GetByIdAsync, CreateAsync, UpdateAsync, DeleteAsync, **UpdateStatusAsync**, **RegisterTeamAsync**, **GetTeamsByTournamentAsync** |

---

### 3.5 Servicios – Lógica de Negocio

#### TeamService
- `CreateAsync`: valida que el nombre sea **único** (lanza `InvalidOperationException` si ya existe).
- `UpdateAsync`: valida existencia del equipo y unicidad del nuevo nombre.
- `DeleteAsync`: valida que el equipo exista.

#### PlayerService
- `CreateAsync`: 
  1. Valida que el `TeamId` exista (lanza `KeyNotFoundException`).
  2. Valida que el `Number` no esté en uso en el mismo equipo (lanza `InvalidOperationException`).
- `GetByTeamAsync`: valida que el equipo exista.
- `UpdateAsync`: valida existencia del jugador, existencia del equipo destino y unicidad de número.

#### RefereeService
- CRUD simple sin validaciones de negocio adicionales.

#### TournamentService
- `CreateAsync`: valida que `EndDate > StartDate`. Fuerza `Status = Pending`.
- `UpdateAsync`: solo permite editar torneos en **Pending**. Valida fechas.
- `DeleteAsync`: solo permite eliminar torneos en **Pending**.
- `UpdateStatusAsync`: **Máquina de estados** — solo permite:
  - `Pending → InProgress` ✅
  - `InProgress → Finished` ✅
  - Cualquier otra transición ❌ (`InvalidOperationException`)
- `RegisterTeamAsync`:
  1. Valida que el torneo exista.
  2. Valida que el torneo esté en **Pending**.
  3. Valida que el equipo exista.
  4. Valida que el equipo no esté ya inscrito.
- `GetTeamsByTournamentAsync`: valida que el torneo exista.

---

## 4. Data Access Layer

### 4.1 LeagueDbContext

Configurado con Fluent API en `OnModelCreating`:

- **Team**: índice único en `Name`.
- **Player**: relación 1:N con Team (`Cascade Delete`), índice único compuesto `(TeamId, Number)`.
- **Referee**: sin relaciones externas.
- **Tournament**: sin índices adicionales.
- **TournamentTeam**: dos FKs con `Cascade Delete` (Tournament y Team), índice único compuesto `(TournamentId, TeamId)`.

### 4.2 GenericRepository\<T\>

Implementa `IGenericRepository<T>`. Usa `DbSet<T>` del contexto.  
- `CreateAsync`: asigna `CreatedAt = DateTime.UtcNow`.
- `UpdateAsync`: asigna `UpdatedAt = DateTime.UtcNow`.
- `DeleteAsync`: busca y elimina si existe.

### 4.3 Repositorios Específicos

| Repositorio             | Hereda de                  | Métodos adicionales con Include/Where               |
|-------------------------|----------------------------|-----------------------------------------------------|
| `TeamRepository`        | `GenericRepository<Team>`  | Búsqueda por nombre (case-insensitive), por ciudad  |
| `PlayerRepository`      | `GenericRepository<Player>`| Búsqueda por equipo e Include de Team               |
| `RefereeRepository`     | `GenericRepository<Referee>`| Búsqueda por nacionalidad (case-insensitive)       |
| `TournamentRepository`  | `GenericRepository<Tournament>`| Búsqueda por status, GetByIdWithTeams (Include TournamentTeams → Team) |
| `TournamentTeamRepository`| `GenericRepository<TournamentTeam>`| Búsqueda por torneo+equipo, con Include de Team |

### 4.4 Migraciones

| Migración                                  | Descripción                                          |
|--------------------------------------------|------------------------------------------------------|
| `20260304200947_InitialDataBase`           | Crea tabla `Teams`                                   |
| `20260311214824_AddPlayerEntity`           | Crea tabla `Players` con FK, índices (TeamId, TeamId+Number) |
| `20260323143541_New3TablesRefereeTournamentAndTournamentTeam` | Crea tablas `Referees`, `Tournaments`, `TournamentTeams` con FK e índice único compuesto |

---

## 5. API Layer

### 5.1 Controllers y Endpoints

#### TeamController — `/api/Team`
| Método   | Ruta          | Descripción                    | Respuesta exitosa |
|----------|---------------|--------------------------------|-------------------|
| GET      | `/`           | Lista todos los equipos        | 200               |
| GET      | `/{id}`       | Busca equipo por ID            | 200 / 404         |
| POST     | `/`           | Crea equipo                    | 201 / 409 (nombre dup.) |
| PUT      | `/{id}`       | Actualiza equipo               | 204 / 404 / 409   |
| DELETE   | `/{id}`       | Elimina equipo                 | 204 / 404         |

#### PlayerController — `/api/Player`
| Método   | Ruta              | Descripción                      | Respuesta exitosa |
|----------|-------------------|----------------------------------|-------------------|
| GET      | `/`               | Lista todos los jugadores        | 200               |
| GET      | `/{id}`           | Busca jugador por ID             | 200 / 404         |
| GET      | `/team/{teamId}`  | Jugadores de un equipo           | 200 / 404         |
| POST     | `/`               | Crea jugador                     | 201 / 404 / 409   |
| PUT      | `/{id}`           | Actualiza jugador                | 204 / 404 / 409   |
| DELETE   | `/{id}`           | Elimina jugador                  | 204 / 404         |

#### RefereeController — `/api/Referee`
| Método   | Ruta     | Descripción           | Respuesta exitosa |
|----------|----------|-----------------------|-------------------|
| GET      | `/`      | Lista todos           | 200               |
| GET      | `/{id}`  | Busca por ID          | 200 / 404         |
| POST     | `/`      | Crea árbitro          | 201               |
| PUT      | `/{id}`  | Actualiza árbitro     | 204 / 404         |
| DELETE   | `/{id}`  | Elimina árbitro       | 204 / 404         |

#### TournamentController — `/api/Tournament`
| Método   | Ruta                | Descripción                        | Respuesta exitosa |
|----------|---------------------|------------------------------------|-------------------|
| GET      | `/`                 | Lista todos los torneos            | 200               |
| GET      | `/{id}`             | Busca torneo (incluye TeamsCount)  | 200 / 404         |
| POST     | `/`                 | Crea torneo                        | 201 / 400 (fechas)|
| PUT      | `/{id}`             | Actualiza torneo (solo Pending)    | 204 / 404 / 409   |
| DELETE   | `/{id}`             | Elimina torneo (solo Pending)      | 204 / 404 / 409   |
| PATCH    | `/{id}/status`      | Cambia estado (máquina de estados) | 204 / 404 / 409   |
| POST     | `/{id}/teams`       | Inscribe equipo                    | 200 / 404 / 409   |
| GET      | `/{id}/teams`       | Lista equipos inscritos            | 200 / 404         |

### 5.2 DTOs

| DTO                     | Tipo     | Campos relevantes                                                |
|-------------------------|----------|------------------------------------------------------------------|
| `TeamRequestDTO`        | Request  | Name, City, Stadium, LogoUrl?, FoundedDate                      |
| `TeamResponseDTO`       | Response | Id, Name, City, Stadium, LogoUrl?, FoundedDate, CreatedAt, UpdatedAt? |
| `PlayerRequestDTO`      | Request  | FirstName, LastName, BirthDate, Number, Position, TeamId        |
| `PlayerResponseDTO`     | Response | Id, FirstName, LastName, BirthDate, Number, Position, TeamId, **TeamName**, CreatedAt, UpdatedAt? |
| `RefereeRequestDTO`     | Request  | FirstName, LastName, Nationality                                |
| `RefereeResponseDTO`    | Response | Id, FirstName, LastName, Nationality, CreatedAt, UpdatedAt?     |
| `TournamentRequestDTO`  | Request  | Name, Season, StartDate, EndDate                                |
| `TournamentResponseDTO` | Response | Id, Name, Season, StartDate, EndDate, Status, **TeamsCount**, CreatedAt, UpdatedAt? |
| `UpdateStatusDTO`       | Request  | Status (TournamentStatus)                                        |
| `RegisterTeamDTO`       | Request  | TeamId                                                           |

### 5.3 AutoMapper (MappingProfile)

| Origen               | Destino              | Configuración especial                              |
|----------------------|----------------------|-----------------------------------------------------|
| `TeamRequestDTO`     | `Team`               | Directa                                             |
| `Team`               | `TeamResponseDTO`    | Directa                                             |
| `PlayerRequestDTO`   | `Player`             | Directa                                             |
| `Player`             | `PlayerResponseDTO`  | `TeamName ← src.Team.Name` (ForMember)              |
| `RefereeRequestDTO`  | `Referee`            | Directa                                             |
| `Referee`            | `RefereeResponseDTO` | Directa                                             |
| `TournamentRequestDTO`| `Tournament`        | Directa                                             |
| `Tournament`         | `TournamentResponseDTO`| `TeamsCount ← src.TournamentTeams.Count` (ForMember, null-safe) |

### 5.4 Program.cs – Registro de dependencias

```
IGenericRepository<> → GenericRepository<>   (Scoped)
ITeamRepository      → TeamRepository         (Scoped)
IPlayerRepository    → PlayerRepository        (Scoped)
IRefereeRepository   → RefereeRepository       (Scoped)
ITournamentRepository → TournamentRepository   (Scoped)
ITournamentTeamRepository → TournamentTeamRepository (Scoped)

ITeamService        → TeamService              (Scoped)
IPlayerService      → PlayerService            (Scoped)
IRefereeService     → RefereeService           (Scoped)
ITournamentService  → TournamentService        (Scoped)
```

---

## 6. Reglas de Negocio Críticas

### Máquina de Estados del Torneo

```
         ┌─────────┐
    ┌───▶│ Pending │──────────────────────────┐
    │    └────┬────┘                           │
    │         │ UpdateStatusAsync              │ ❌ directo
    │         ▼                               │
    │  ┌────────────┐                         │
    │  │ InProgress │────────────────────────▶▼
    │  └─────┬──────┘              ┌──────────────┐
    │        │ UpdateStatusAsync   │   Finished   │
    │        └────────────────────▶└──────────────┘
    │
    └── ❌ No se puede volver a Pending desde InProgress ni Finished
        ❌ No se puede ir de Pending directamente a Finished
```

### Validaciones de Inscripción de Equipos
1. El torneo debe existir.
2. El torneo debe estar en estado **Pending**.
3. El equipo debe existir.
4. El equipo no puede estar ya inscrito en el mismo torneo.

### Restricciones de Edición/Eliminación de Torneos
- Solo se pueden **editar** o **eliminar** torneos en estado **Pending**.
- Los torneos **InProgress** o **Finished** son inmutables (retorna 409 Conflict).

### Número de Camiseta Único por Equipo
- El campo `Number` es único dentro del mismo equipo.
- Dos equipos distintos pueden tener jugadores con el mismo número.

---

## 7. Flujo de Dependencias por Capa

```
API Controller
    │
    ├── IMapper (AutoMapper)
    └── IXxxService
            │
            └── IXxxRepository (1 o más)
                        │
                        └── LeagueDbContext (EF Core → SQL Server)
```

---

## 8. Estado Actual del Proyecto de Pruebas

El proyecto `SportsLeague.Tests` se encuentra en estado inicial:
- Target framework: `net5.0` (desactualizado; el resto de proyectos usa `net10.0`)
- Dependencias: `xunit 2.4.1`, `xunit.runner.visualstudio 2.4.3`
- Único test existente: `HelloWorldTest` — verifica que `1 + 1 == 2`
- **No existen pruebas reales** de servicios, repositorios ni controladores.
