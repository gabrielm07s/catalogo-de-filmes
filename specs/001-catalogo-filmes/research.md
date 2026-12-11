# Research: Catálogo de Filmes

## R1. Persistência entre requisições

- **Decision**: `FilmeRepository` registrado como **Singleton**, com `List<Filme>` interna e um objeto `lock`.
- **Rationale**: o enunciado pede dados mantidos entre requisições, sem banco. Um Singleton vive
  enquanto a aplicação roda; o `lock` evita corrupção da lista e `Id` repetido em requisições simultâneas.
- **Alternatives considered**: `ConcurrentDictionary` (descartado: o enunciado pede `List<Filme>`);
  repositório Scoped com lista `static` (descartado: esconde o tempo de vida que o DI já expressa).

## R2. Atomicidade da regra de duplicidade

- **Decision**: o `FilmeService` executa "verificar duplicidade + gravar" dentro de um `lock` estático.
- **Rationale**: sem isso, duas requisições simultâneas com o mesmo título e diretor podem passar
  na verificação e gravar duplicados. A regra fica no Application (não no repositório), como manda a constituição.
- **Alternatives considered**: mover a verificação para dentro do repositório (descartado: mistura
  regra de negócio com persistência).

## R3. Onde validar

- **Decision**: invariantes (Titulo/Diretor obrigatórios, faixa do ano) no construtor e no método
  `Atualizar` da entidade `Filme`, lançando `DomainException`. Duplicidade no serviço.
- **Rationale**: a entidade nunca existe em estado inválido; o Domain continua sem dependências.
- **Alternatives considered**: DataAnnotations nos DTOs (descartado como fonte principal: a regra
  ficaria fora do domínio e "ano ≤ ano atual" não é estático).

## R4. Mapeamento de erros HTTP

- **Decision**: exceções específicas (`DomainException`, `NotFoundException`, `ConflictException`)
  convertidas em `ProblemDetails` por um único `IExceptionHandler` na API.
- **Rationale**: controllers ficam finos, sem `try/catch` repetido; formato padrão RFC 9457.
- **Alternatives considered**: tipo `Result` retornado pelo serviço (descartado: mais código para um CRUD simples).

## R5. OpenAPI

- **Decision**: `Microsoft.AspNetCore.OpenApi` (`AddOpenApi` / `MapOpenApi`), documento em `/openapi/v1.json`.
- **Rationale**: é o suporte nativo do template .NET 10; o Swashbuckle não vem mais no template.
- **Alternatives considered**: Swashbuckle (descartado: dependência extra).

## R6. Imutabilidade do Id

- **Decision**: o DTO de entrada não tem `Id`; o `Id` vem só da rota. Na entidade, `Id` tem setter
  privado e só é atribuído uma vez pelo repositório via `DefinirId`.
- **Rationale**: atende à regra "gerado automaticamente e não pode ser alterado" sem validação extra.
