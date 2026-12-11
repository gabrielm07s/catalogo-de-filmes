# Contrato HTTP: `/api/filmes`

Corpo de entrada (POST e PUT) — `FilmeRequestDto`:

```json
{ "titulo": "Matrix", "diretor": "Lana e Lilly Wachowski", "anoLancamento": 1999, "disponivel": true }
```

Corpo de saída — `FilmeResponseDto`:

```json
{ "id": 1, "titulo": "Matrix", "diretor": "Lana e Lilly Wachowski", "anoLancamento": 1999, "disponivel": true }
```

Erros: `application/problem+json` (`ProblemDetails`) com `status`, `title` e `detail`.

| Método | Rota | Sucesso | Erros |
|--------|------|---------|-------|
| GET | `/api/filmes` | 200 + lista (vazia se não houver filmes) | — |
| GET | `/api/filmes/{id}` | 200 + filme | 404 |
| POST | `/api/filmes` | 201 + filme + header `Location: /api/filmes/{id}` | 400, 409 |
| PUT | `/api/filmes/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/filmes/{id}` | 204 | 404 |

Ordem das verificações no PUT: 404 (inexistente) → 400 (dados inválidos) → 409 (duplicidade).
Ordem no POST: 400 → 409.

Documento OpenAPI gerado: `GET /openapi/v1.json` (ambiente Development).
