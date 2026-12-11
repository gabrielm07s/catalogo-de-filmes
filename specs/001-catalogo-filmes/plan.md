# Implementation Plan: Catálogo de Filmes

**Branch**: `feat/catalogo-filmes-sdd` | **Date**: 2026-12-10 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-catalogo-filmes/spec.md`

## Summary

API REST para o CRUD da entidade `Filme`, com regras de validação e unicidade (Titulo + Diretor sem
diferenciar maiúsculas e minúsculas). Implementação em ASP.NET Core Web API (.NET 10) com
Controllers, DDD simplificado em quatro projetos, Repository Pattern com `List<Filme>` em memória
registrada como Singleton, DTOs na fronteira da API e documento OpenAPI.

## Technical Context

**Language/Version**: C# 14 / .NET 10

**Primary Dependencies**: ASP.NET Core (Controllers), `Microsoft.AspNetCore.OpenApi` 10.0.x

**Storage**: `List<Filme>` em memória, dentro de um repositório Singleton protegido por `lock`

**Testing**: xUnit + `Microsoft.AspNetCore.Mvc.Testing` (testes de integração HTTP cobrindo os cenários de aceitação)

**Target Platform**: servidor Kestrel (Windows/Linux/macOS)

**Project Type**: web-service (API REST)

**Performance Goals**: não há metas específicas (uso didático)

**Constraints**: sem banco de dados, sem Entity Framework, sem autenticação, sem interface gráfica

**Scale/Scope**: 1 entidade, 5 endpoints

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Princípio | Como o plano atende | Status |
|-----------|---------------------|--------|
| I. Código simples | Uma entidade, um serviço, um controller, um repositório; sem pacotes além do OpenAPI | OK |
| II. Camadas | Domain sem referências; Application → Domain; Infrastructure → Domain; API → Application + Infrastructure (só DI) | OK |
| III. Repository Pattern | `IFilmeRepository` em Domain; `FilmeRepository` em Infrastructure | OK |
| IV. Injeção de dependência | Repositório Singleton, serviço Scoped, tudo via construtor | OK |
| V. Validação | Invariantes na entidade `Filme`; duplicidade no `FilmeService` antes de gravar | OK |
| VI. HTTP | 200/201/204/400/404/409 com `ProblemDetails`; API só expõe DTOs | OK |
| VII. Documentação | OpenAPI em `/openapi/v1.json`; README com build/execução | OK |

Re-check pós-design: sem violações. O projeto de testes é a única adição (ver Complexity Tracking).

## Project Structure

### Documentation (this feature)

```text
specs/001-catalogo-filmes/
├── plan.md              # Este arquivo
├── research.md          # Decisões técnicas (Phase 0)
├── data-model.md        # Entidade e regras (Phase 1)
├── quickstart.md        # Como executar e testar (Phase 1)
├── contracts/
│   └── filmes-api.md    # Contrato HTTP dos endpoints (Phase 1)
└── tasks.md             # Gerado por /speckit-tasks
```

### Source Code (repository root)

```text
CatalogoFilmes.slnx
src/
├── CatalogoFilmes.Domain/
│   ├── Entities/Filme.cs
│   ├── Exceptions/DomainException.cs
│   └── Repositories/IFilmeRepository.cs
├── CatalogoFilmes.Application/
│   ├── DTOs/FilmeRequestDto.cs
│   ├── DTOs/FilmeResponseDto.cs
│   ├── Exceptions/NotFoundException.cs
│   ├── Exceptions/ConflictException.cs
│   ├── Services/IFilmeService.cs
│   └── Services/FilmeService.cs
├── CatalogoFilmes.Infrastructure/
│   └── Repositories/FilmeRepository.cs
└── CatalogoFilmes.API/
    ├── Controllers/FilmesController.cs
    ├── ExceptionHandling/ExcecaoHandler.cs
    └── Program.cs
tests/
└── CatalogoFilmes.Tests/
    └── FilmesApiTests.cs
```

**Structure Decision**: quatro projetos definidos na seção 3.5 do enunciado, sob `src/`, mais um
projeto de testes sob `tests/`. Referências:

```text
API ──► Application ──► Domain
 └────► Infrastructure ─┘
```

## Fluxo de uma requisição

1. `FilmesController` recebe o `FilmeRequestDto` e chama `IFilmeService`.
2. `FilmeService` cria/atualiza a entidade `Filme` (que valida suas invariantes e lança
   `DomainException`), verifica duplicidade via `IFilmeRepository` (lança `ConflictException`) e
   grava. Inexistente lança `NotFoundException`.
3. `ExcecaoHandler` (implementa `IExceptionHandler`) converte as exceções em `ProblemDetails`:
   `DomainException` → 400, `NotFoundException` → 404, `ConflictException` → 409.
4. O controller devolve `FilmeResponseDto` (nunca a entidade).

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
|-----------|------------|-------------------------------------|
| Projeto extra `CatalogoFilmes.Tests` | A constituição exige que o código passe nos testes antes do commit; os testes provam os cenários de aceitação da spec | Testar só manualmente pelo navegador/curl não deixa evidência repetível |
