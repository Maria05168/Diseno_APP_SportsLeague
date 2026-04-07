# Extracted Project Plan
> Source: EventoEvaluativo2_Practica_SportsLeague.pdf — Extracted: 2026-04-04

## 1. Project Overview
Evento Evaluativo #2 — Práctica Individual (valor 20%). Extender la API SportsLeague para gestionar la entidad Sponsor (Patrocinador) con CRUD completo y su relación N:M con Tournament a través de la tabla intermedia TournamentSponsor. El proyecto sigue la arquitectura N-Layer existente (Domain → DataAccess → API).

## 2. Technology Stack
| Layer | Technology | Version |
|---|---|---|
| Language | C# | .NET 8 |
| Framework | ASP.NET Core Web API | 8.x |
| ORM | Entity Framework Core | 8.x |
| Database | SQL Server | - |
| Mapper | AutoMapper | - |
| Docs | Swagger (Swashbuckle) | - |

## 3. Architecture Summary
Arquitectura N-Layer:
- **Domain**: Entidades, Enums, Interfaces de Repositories y Services, implementación de Services
- **DataAccess**: DbContext, Migrations, implementación de Repositories (heredan de GenericRepository)
- **API**: Controllers, DTOs (Request/Response), MappingProfile con AutoMapper

## 4. Functional Requirements
| # | Feature | Priority | Notes |
|---|---|---|---|
| F-01 | Entidad Sponsor con propiedades requeridas | High | Id, Name, ContactEmail, Phone, WebsiteUrl, Category, CreatedAt, UpdatedAt. Extiende AuditBase |
| F-02 | Enum SponsorCategory | High | Main=0, Gold=1, Silver=2, Bronze=3 |
| F-03 | Entidad TournamentSponsor (N:M) | High | Id, TournamentId, SponsorId, ContractAmount, JoinedAt. Extiende AuditBase |
| F-04 | DbContext: DbSet + índices únicos | High | Índice único en Sponsor.Name; índice compuesto en (TournamentId, SponsorId) |
| F-05 | ISponsorRepository + SponsorRepository | High | Hereda GenericRepository; agrega ExistsByNameAsync |
| F-06 | ITournamentSponsorRepository + TournamentSponsorRepository | High | GetByTournamentIdAsync, GetBySponsorIdAsync, GetByTournamentAndSponsorAsync |
| F-07 | ISponsorService + SponsorService con validaciones | High | CRUD + vincular/desvincular con todas las validaciones del punto 4.5 |
| F-08 | SponsorRequestDTO + SponsorResponseDTO | High | - |
| F-09 | TournamentSponsorRequestDTO + TournamentSponsorResponseDTO | High | - |
| F-10 | AutoMapper mappings en MappingProfile | High | Sponsor↔DTOs, TournamentSponsor↔DTOs |
| F-11 | SponsorController con 8 endpoints | High | 5 CRUD + 3 de vinculación |
| F-12 | Agregar Navigation Property a Tournament | High | ICollection<TournamentSponsor> |
| F-13 | Registrar dependencias en Program.cs | High | ISponsorRepository, ITournamentSponsorRepository, ISponsorService |
| F-14 | Migración AddSponsor_TournamentSponsor | High | Tablas Sponsors y TournamentSponsors en SQL Server |

## 5. Non-Functional Requirements
| # | Requirement | Detail |
|---|---|---|
| NF-01 | Validaciones de negocio | Name duplicado → 409, Email inválido → 409, entidades no existen → 404, vinculación duplicada → 409, ContractAmount ≤ 0 → 409 |
| NF-02 | HTTP Status Codes | 200 GET, 201 POST, 204 PUT/DELETE, 404 no encontrado, 409 conflicto |
| NF-03 | Swagger funcional | Todos los endpoints visibles y ejecutables |

## 6. Implementation Plan
| Phase | Name | Deliverables | Dependencies |
|---|---|---|---|
| 1 | Domain Layer | Enum, Entities, Interfaces, Service | — |
| 2 | DataAccess Layer | Repositories, DbContext updates | Phase 1 |
| 3 | API Layer | DTOs, MappingProfile, Controller, Program.cs | Phase 2 |
| 4 | Migration | EF migration + apply | Phase 3 |

## 7. Ambiguities & Open Questions
- [x] ¿TournamentSponsor extiende AuditBase? → Sí, igual que TournamentTeam (para compatibilidad con GenericRepository)
- [x] ¿Lógica de vinculación en SponsorService o servicio separado? → SponsorService (igual que TournamentTeam en TournamentService)

## 8. Relevant Excerpts
> "El CRUD de Sponsor debe usar el patrón de GenericRepository que ya existe en el proyecto."
> "SponsorRepository SÍ necesita métodos adicionales propios... como ExistsByNameAsync"
> "La relación N:M de TournamentSponsor sigue el mismo patrón de TournamentTeam que implementaste en la Fase 3."
> "8 endpoints... GET all, GET by id, POST, PUT, DELETE + POST /id/tournaments, GET /id/tournaments, DELETE /id/tournaments/{tid}"
