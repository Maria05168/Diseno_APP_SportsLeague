# Phase Report: Domain Layer — Sponsor Entity
> Date: 2026-04-04 | Project: SportsLeague API — Evento Evaluativo #2

## Summary
Se implementó la capa de dominio completa para la entidad Sponsor. Esto incluye el enum SponsorCategory, las entidades Sponsor y TournamentSponsor (ambas extendiendo AuditBase), las interfaces de repositorios y servicio, y la implementación completa del SponsorService con todas las validaciones de negocio requeridas.

## Files Changed
| File | Action | Description |
|---|---|---|
| `SportsLeague.Domain/Enums/SponsorCategory.cs` | Created | Enum con valores Main=0, Gold=1, Silver=2, Bronze=3 |
| `SportsLeague.Domain/Entities/Sponsor.cs` | Created | Entidad Sponsor extendiendo AuditBase con todas las propiedades requeridas y Navigation Property |
| `SportsLeague.Domain/Entities/TournamentSponsor.cs` | Created | Entidad tabla intermedia con FK, Navigation Properties, ContractAmount y JoinedAt |
| `SportsLeague.Domain/Entities/Tournament.cs` | Modified | Agregada Navigation Property `ICollection<TournamentSponsor> TournamentSponsors` |
| `SportsLeague.Domain/Interfaces/Repositories/ISponsorRepository.cs` | Created | Extiende IGenericRepository, agrega ExistsByNameAsync y ExistsByNameExcludingIdAsync |
| `SportsLeague.Domain/Interfaces/Repositories/ITournamentSponsorRepository.cs` | Created | Métodos específicos: GetByTournamentAndSponsorAsync, GetByTournamentIdAsync, GetBySponsorIdAsync |
| `SportsLeague.Domain/Interfaces/Services/ISponsorService.cs` | Created | CRUD de Sponsor + vincular/listar/desvincular torneos |
| `SportsLeague.Domain/Services/SponsorService.cs` | Created | Implementación completa con todas las validaciones de negocio del punto 4.5 |

## Implementation Notes
- TournamentSponsor extiende AuditBase (igual que TournamentTeam) para compatibilidad con GenericRepository<T>
- La lógica de vinculación (LinkToTournamentAsync, GetTournamentsBySponsorAsync, UnlinkFromTournamentAsync) se colocó en SponsorService (mismo patrón que TournamentService maneja RegisterTeamAsync)
- Email validation usa Regex compilado para eficiencia
- ExistsByNameExcludingIdAsync permite validar nombre duplicado en updates sin falso positivo

## Bugs & Fixes
| # | Bug | Fix Applied |
|---|---|---|
| 1 | Update sin ExcludingId fallaría si el mismo registro mantiene el mismo nombre | Agregado ExistsByNameExcludingIdAsync que excluye el propio ID al verificar duplicados |

## Security Checks
- [x] No hardcoded secrets
- [x] Inputs validated at system boundaries (email format, ContractAmount > 0, nombre duplicado)
- [x] OWASP Top 10: sin SQL injection (Entity Framework parameterized queries); sin exposición de datos sensibles

## Pending / Next Steps
- [x] Implementar DataAccess layer (Repositories + DbContext)
