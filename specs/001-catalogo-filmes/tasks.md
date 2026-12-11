---

description: "Task list for Catálogo de Filmes"
---

# Tasks: Catálogo de Filmes

**Input**: Design documents from `/specs/001-catalogo-filmes/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/filmes-api.md

**Tests**: testes de integração HTTP incluídos (exigidos pela constituição antes do commit).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependência)
- **[Story]**: história de usuário da spec (US1..US4)

## Phase 1: Setup

**Purpose**: solução, projetos e referências

- [x] T001 Criar `.gitignore` de .NET e a solução `CatalogoFilmes.slnx` na raiz
- [x] T002 [P] Criar projeto classlib `src/CatalogoFilmes.Domain` (net10.0, sem referências)
- [x] T003 [P] Criar projeto classlib `src/CatalogoFilmes.Application` referenciando Domain
- [x] T004 [P] Criar projeto classlib `src/CatalogoFilmes.Infrastructure` referenciando Domain
- [x] T005 Criar projeto webapi `src/CatalogoFilmes.API` (Controllers) referenciando Application e Infrastructure, com `Microsoft.AspNetCore.OpenApi` e `Properties/launchSettings.json` na porta 5080
- [x] T006 Criar projeto de testes `tests/CatalogoFilmes.Tests` (xUnit + `Microsoft.AspNetCore.Mvc.Testing`) referenciando a API
- [x] T007 Adicionar todos os projetos à solução e confirmar `dotnet build`

---

## Phase 2: Foundational (bloqueia todas as histórias)

- [x] T008 [P] Criar `DomainException` em `src/CatalogoFilmes.Domain/Exceptions/DomainException.cs`
- [x] T009 Criar entidade `Filme` com validações, `Atualizar` e `DefinirId` em `src/CatalogoFilmes.Domain/Entities/Filme.cs`
- [x] T010 Criar interface `IFilmeRepository` em `src/CatalogoFilmes.Domain/Repositories/IFilmeRepository.cs`
- [x] T011 Implementar `FilmeRepository` (List em memória + `lock` + Id sequencial) em `src/CatalogoFilmes.Infrastructure/Repositories/FilmeRepository.cs`
- [x] T012 [P] Criar DTOs `FilmeRequestDto` e `FilmeResponseDto` em `src/CatalogoFilmes.Application/DTOs/`
- [x] T013 [P] Criar `NotFoundException` e `ConflictException` em `src/CatalogoFilmes.Application/Exceptions/`
- [x] T014 Criar `IFilmeService` em `src/CatalogoFilmes.Application/Services/IFilmeService.cs`
- [x] T015 Criar `ExcecaoHandler` (`IExceptionHandler` → ProblemDetails 400/404/409) em `src/CatalogoFilmes.API/ExceptionHandling/ExcecaoHandler.cs`
- [x] T016 Configurar `Program.cs`: controllers, OpenAPI, ProblemDetails, exception handler e DI (repositório Singleton, serviço Scoped)

**Checkpoint**: fundação pronta.

---

## Phase 3: User Story 1 - Cadastrar filme (P1) 🎯 MVP

**Goal**: POST `/api/filmes` com validação e duplicidade.

**Independent Test**: POST válido → 201 + Location; inválido → 400; duplicado (case-insensitive) → 409.

- [x] T017 [US1] Teste de integração dos cenários de cadastro (incluindo `Disponivel` omitido → `true`, espaços nas pontas removidos e ano atual aceito) em `tests/CatalogoFilmes.Tests/FilmesApiTests.cs`
- [x] T018 [US1] Implementar `FilmeService.Criar` (valida via entidade, verifica duplicidade e grava sob `lock`) em `src/CatalogoFilmes.Application/Services/FilmeService.cs`
- [x] T019 [US1] Implementar `POST` em `src/CatalogoFilmes.API/Controllers/FilmesController.cs` retornando `CreatedAtAction`

---

## Phase 4: User Story 2 - Listar e consultar (P1)

**Independent Test**: GET lista vazia → 200 []; GET por Id existente → 200; inexistente → 404.

- [x] T020 [US2] Testes de listagem e consulta em `tests/CatalogoFilmes.Tests/FilmesApiTests.cs`
- [x] T021 [US2] Implementar `FilmeService.ObterTodos` e `ObterPorId` (lança `NotFoundException`)
- [x] T022 [US2] Implementar `GET /api/filmes` e `GET /api/filmes/{id}` no controller

---

## Phase 5: User Story 3 - Atualizar filme (P2)

**Independent Test**: PUT válido → 204; inexistente → 404; inválido → 400 sem alterar; duplicado com outro → 409; mesmo filme sem mudar título/diretor → 204.

- [x] T023 [US3] Testes de atualização (incluindo `Id` no corpo ignorado) em `tests/CatalogoFilmes.Tests/FilmesApiTests.cs`
- [x] T024 [US3] Implementar `FilmeService.Atualizar` (404 → validação → duplicidade ignorando o próprio Id → grava)
- [x] T025 [US3] Implementar `PUT /api/filmes/{id}` no controller retornando `NoContent`

---

## Phase 6: User Story 4 - Excluir filme (P3)

**Independent Test**: DELETE existente → 204 e GET posterior → 404; inexistente → 404.

- [x] T026 [US4] Testes de exclusão em `tests/CatalogoFilmes.Tests/FilmesApiTests.cs`
- [x] T027 [US4] Implementar `FilmeService.Remover` (lança `NotFoundException`)
- [x] T028 [US4] Implementar `DELETE /api/filmes/{id}` no controller retornando `NoContent`

---

## Phase 7: Polish

- [x] T029 [P] Documentar endpoints com `ProducesResponseType` para o OpenAPI refletir 200/201/204/400/404/409
- [x] T030 [P] Escrever `README.md` com pré-requisitos, build, testes, execução e endpoints
- [x] T031 [P] Escrever `respostas.md` com as questões teóricas, dificuldades, correções e conclusão
- [x] T032 Executar `dotnet build` e `dotnet test` e validar o quickstart

## Dependencies & Execution Order

- Phase 1 → Phase 2 → Phases 3–6 (US1 primeiro, pois as demais dependem de cadastrar filmes) → Phase 7.
- Dentro de cada história: teste → serviço → controller.
- Tarefas [P] da mesma fase tocam arquivos distintos.
