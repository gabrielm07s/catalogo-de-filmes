# Quickstart: Catálogo de Filmes

Pré-requisito: .NET 10 SDK (`dotnet --version` deve mostrar `10.x`).

```bash
dotnet build
dotnet test
dotnet run --project src/CatalogoFilmes.API
```

A API sobe em `http://localhost:5080`. Documento OpenAPI: `http://localhost:5080/openapi/v1.json`.

Validação manual (cenários da spec):

```bash
curl -i http://localhost:5080/api/filmes                                   # 200 []
curl -i -X POST http://localhost:5080/api/filmes -H "Content-Type: application/json" \
  -d '{"titulo":"Matrix","diretor":"Wachowski","anoLancamento":1999}'       # 201
curl -i -X POST http://localhost:5080/api/filmes -H "Content-Type: application/json" \
  -d '{"titulo":"MATRIX","diretor":"wachowski","anoLancamento":1999}'       # 409
curl -i -X POST http://localhost:5080/api/filmes -H "Content-Type: application/json" \
  -d '{"titulo":"   ","diretor":"X","anoLancamento":1999}'                  # 400
curl -i http://localhost:5080/api/filmes/1                                 # 200
curl -i -X PUT http://localhost:5080/api/filmes/1 -H "Content-Type: application/json" \
  -d '{"titulo":"Matrix","diretor":"Wachowski","anoLancamento":1999,"disponivel":false}'  # 204
curl -i -X DELETE http://localhost:5080/api/filmes/1                       # 204
curl -i http://localhost:5080/api/filmes/1                                 # 404
```
