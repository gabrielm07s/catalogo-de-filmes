# Catálogo de Filmes Constitution

## Core Principles

### I. Código Simples (KISS / YAGNI)

- O código MUST ser o mais simples possível que atenda à especificação.
- NÃO implementar funcionalidades fora do escopo da especificação (ex.: avaliações, usuários,
  autenticação, paginação, filtros, interface gráfica).
- NÃO adicionar abstrações, pacotes ou camadas que não tenham uso concreto na feature.

**Razão**: o objetivo é um CRUD didático e verificável; complexidade extra dificulta a revisão.

### II. Separação de Responsabilidades em Camadas (DDD simplificado)

A solução MUST ser organizada em quatro projetos com dependências unidirecionais:

- **Domain**: entidade, regras de negócio e contrato do repositório. Não depende de nenhum outro projeto.
- **Application**: serviços (casos de uso) e DTOs. Depende apenas de Domain.
- **Infrastructure**: implementação concreta do repositório. Depende apenas de Domain.
- **API**: controllers, configuração, OpenAPI e injeção de dependência. Depende de Application e
  referencia Infrastructure somente para registrar a implementação no contêiner de DI.

Controllers NÃO contêm regra de negócio e NÃO acessam o repositório diretamente.

**Razão**: isolar o domínio permite trocar a persistência sem alterar regras de negócio.

### III. Repository Pattern

- O acesso a dados MUST passar por uma interface de repositório definida no Domain
  (`IFilmeRepository`).
- A implementação MUST ficar em Infrastructure.
- Nenhuma camada acima do Domain conhece a forma de armazenamento.

### IV. Injeção de Dependência

- Toda dependência entre classes MUST ser recebida via construtor e registrada no contêiner de DI
  nativo do ASP.NET Core.
- NÃO usar `new` para serviços ou repositórios fora do registro de DI.
- O repositório em memória MUST ser Singleton para preservar os dados entre requisições, com
  acesso protegido contra concorrência.

### V. Validação de Regras de Negócio

- Regras de negócio MUST ser verificadas antes de qualquer gravação.
- Invariantes da entidade (campos obrigatórios, faixas de valores) ficam no Domain.
- Regras que dependem do conjunto de dados (ex.: duplicidade) ficam no serviço de Application,
  consultando o repositório.
- Entrada inválida NUNCA é gravada.

### VI. Padronização HTTP

- Rotas seguem REST sob `/api/{recurso}`.
- Códigos de resposta: 200 (consulta), 201 + `Location` (criação), 204 (atualização/exclusão),
  400 (dados inválidos), 404 (inexistente), 409 (duplicidade).
- Erros retornam corpo no formato `ProblemDetails` (RFC 9457).
- A API expõe e recebe DTOs, nunca a entidade de domínio.

### VII. Documentação

- A API MUST publicar documento OpenAPI.
- O README MUST conter instruções de build e execução.
- Os artefatos do Spec Kit (constitution, spec, plan, tasks) são versionados junto ao código.

## Restrições Técnicas

- Plataforma: C#, .NET 10, ASP.NET Core Web API com Controllers.
- Persistência: lista em memória (`List<Filme>`); dados podem ser perdidos ao reiniciar.
- Proibido: banco de dados, Entity Framework, autenticação, interface gráfica.
- Dependências externas: apenas as do SDK e o pacote OpenAPI oficial da Microsoft.

## Fluxo de Desenvolvimento

- Seguir o fluxo SDD: Constitution → Specify → Clarify → Plan → Tasks → Analyze → Implement.
- Cada etapa gera um commit próprio, para que o histórico demonstre o processo.
- Toda mudança de código MUST compilar (`dotnet build`) e passar nos testes antes do commit.

## Governance

- Esta constituição prevalece sobre qualquer outra prática do projeto.
- Alterações exigem atualização deste arquivo, incremento de versão semântica e revisão dos
  artefatos dependentes (spec, plan, tasks).
- Toda revisão de código MUST verificar conformidade com os princípios acima; complexidade extra
  precisa ser justificada no `plan.md` (seção Complexity Tracking).

**Version**: 1.0.0 | **Ratified**: 2026-12-10 | **Last Amended**: 2026-12-10
