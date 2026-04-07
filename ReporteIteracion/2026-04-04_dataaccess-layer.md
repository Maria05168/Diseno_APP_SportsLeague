# Phase Report: DataAccess Layer — Repositories & DbContext
> Date: 2026-04-04 | Project: SportsLeague API — Evento Evaluativo #2

## Summary
Se implementaron los repositorios SponsorRepository y TournamentSponsorRepository heredando de GenericRepository, y se actualizó LeagueDbContext con los DbSets y la configuración Fluent API para las nuevas entidades, incluyendo índices únicos.

## Files Changed
| File | Action | Description |
|---|---|---|
| `SportsLeague.DataAccess/Repositories/SponsorRepository.cs` | Created | Hereda GenericRepository<Sponsor>; agrega ExistsByNameAsync y ExistsByNameExcludingIdAsync |
| `SportsLeague.DataAccess/Repositories/TournamentSponsorRepository.cs` | Created | Métodos con Include para Navigation Properties; GetByTournamentIdAsync, GetBySponsorIdAsync, GetByTournamentAndSponsorAsync |
| `SportsLeague.DataAccess/Context/LeagueDbContext.cs` | Modified | DbSet<Sponsor>, DbSet<TournamentSponsor>; configuración Fluent API completa con FK, índice único en Sponsor.Name, índice compuesto en (TournamentId, SponsorId) |
| `SportsLeague.DataAccess/Migrations/20260405015755_AddSponsor_TournamentSponsor.cs` | Created | Migración generada por `dotnet ef migrations add` — crea tablas Sponsors y TournamentSponsors |

## Implementation Notes
- Índice único en `Sponsor.Name` evita patrocinadores duplicados a nivel de base de datos (además de validación en Service)
- Índice compuesto único en `(TournamentId, SponsorId)` evita vinculaciones duplicadas a nivel DB
- `ContractAmount` configurado como `decimal(18,2)` para precisión monetaria
- Las relaciones usan `OnDelete(DeleteBehavior.Cascade)` para mantener consistencia
- GetByTournamentIdAsync y GetBySponsorIdAsync usan `.Include()` para cargar Navigation Properties necesarias para los DTOs Response

## Bugs & Fixes
| # | Bug | Fix Applied |
|---|---|---|
| — | Sin bugs identificados | — |

## Security Checks
- [x] No hardcoded secrets
- [x] Inputs validated at system boundaries
- [x] OWASP Top 10: Entity Framework previene SQL injection; índices únicos previenen data integrity issues

## Pending / Next Steps
- [x] Implementar API layer (DTOs, AutoMapper, Controller, Program.cs)
