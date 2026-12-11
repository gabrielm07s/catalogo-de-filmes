# Catálogo de Filmes — API REST com Spec-Driven Development

API REST em ASP.NET Core (.NET 10) para gerenciar os filmes de um catálogo, desenvolvida com o
fluxo SDD do [GitHub Spec Kit](https://github.com/github/spec-kit).

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) — confira com `dotnet --version`
- Git

## Como executar

```bash
dotnet build
dotnet test
dotnet run --project src/CatalogoFilmes.API
```

A API sobe em `http://localhost:5080`.

- Documento OpenAPI: `http://localhost:5080/openapi/v1.json` (ambiente Development)
- Os dados ficam em memória: persistem entre requisições e se perdem ao reiniciar a aplicação.

## Endpoints

| Método | Rota | Sucesso | Erros |
|--------|------|---------|-------|
| GET | `/api/filmes` | 200 (lista, vazia se não houver filmes) | — |
| GET | `/api/filmes/{id}` | 200 | 404 |
| POST | `/api/filmes` | 201 + `Location` | 400, 409 |
| PUT | `/api/filmes/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/filmes/{id}` | 204 | 404 |

Exemplo de corpo (POST/PUT):

```json
{ "titulo": "Matrix", "diretor": "Lana e Lilly Wachowski", "anoLancamento": 1999, "disponivel": true }
```

Regras: título e diretor obrigatórios (não podem ser só espaços); ano entre 1 e o ano atual;
não pode haver dois filmes com o mesmo título e diretor (sem diferenciar maiúsculas e minúsculas);
o `Id` é gerado automaticamente e não muda. Erros voltam em `application/problem+json`.

Exemplos com `curl`: [quickstart.md](specs/001-catalogo-filmes/quickstart.md).

## Arquitetura

```text
src/
├── CatalogoFilmes.Domain          # Entidade Filme, regras de negócio, IFilmeRepository (sem dependências)
├── CatalogoFilmes.Application     # DTOs, FilmeService (casos de uso)          → Domain
├── CatalogoFilmes.Infrastructure  # FilmeRepository com List<Filme> em memória → Domain
└── CatalogoFilmes.API             # Controller, DI, OpenAPI, ProblemDetails   → Application, Infrastructure
tests/
└── CatalogoFilmes.Tests           # Testes de integração HTTP dos cenários de aceitação
```

## Artefatos SDD (Spec Kit)

| Etapa | Artefato |
|-------|----------|
| Constitution | [.specify/memory/constitution.md](.specify/memory/constitution.md) |
| Specify + Clarify | [specs/001-catalogo-filmes/spec.md](specs/001-catalogo-filmes/spec.md) |
| Plan | [plan.md](specs/001-catalogo-filmes/plan.md), [research.md](specs/001-catalogo-filmes/research.md), [data-model.md](specs/001-catalogo-filmes/data-model.md), [contracts/](specs/001-catalogo-filmes/contracts/filmes-api.md), [quickstart.md](specs/001-catalogo-filmes/quickstart.md) |
| Tasks | [tasks.md](specs/001-catalogo-filmes/tasks.md) |
| Analyze | [analysis.md](specs/001-catalogo-filmes/analysis.md) |
| Implement | código em `src/` e `tests/` |

Respostas das questões teóricas: [respostas.md](respostas.md).
