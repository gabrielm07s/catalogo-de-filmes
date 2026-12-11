# Respostas — Atividade SDD

## Questão 1 — Conceitos de SDD

**Spec-Driven Development (SDD)** é uma forma de desenvolver software em que a especificação é o
artefato central do projeto, e não o código. Antes de pedir qualquer implementação, define-se por
escrito *o que* o sistema deve fazer (requisitos, histórias de usuário, critérios de aceitação),
*sob quais princípios* (constituição) e *como* será construído (plano técnico e tarefas). O código
passa a ser uma consequência da especificação: se a especificação muda, o código é ajustado a partir
dela.

**Principais características:**

- A especificação é escrita primeiro, em linguagem natural estruturada, e versionada junto ao código.
- O trabalho é dividido em etapas com artefatos próprios (princípios → requisitos → plano → tarefas → código).
- Os requisitos são testáveis: cada história tem cenários "Dado / Quando / Então".
- Ambiguidades são resolvidas explicitamente (etapa de esclarecimento) antes do planejamento.
- Há verificação de consistência entre os artefatos antes de implementar.

**Diferença em relação a usar apenas prompts:** no desenvolvimento só por prompts ("vibe coding"),
cada pedido à IA carrega apenas o contexto daquela mensagem. A IA preenche as lacunas com suposições
próprias, que mudam de um prompt para outro, e as decisões ficam espalhadas no histórico do chat.
O resultado costuma funcionar no caminho feliz, mas esquece regras (por exemplo, a duplicidade na
atualização) ou ignora a arquitetura pedida. No SDD, a IA recebe sempre o mesmo contexto estável
(constituição, spec, plano e tarefas), as decisões ficam registradas em arquivos e o resultado pode
ser conferido contra critérios objetivos.

**Duas vantagens do SDD:**

1. **Previsibilidade e rastreabilidade:** cada linha de código pode ser ligada a uma tarefa, que se
   liga a um requisito. Fica fácil verificar se tudo o que foi pedido foi feito, e nada além disso.
2. **Menos retrabalho:** erros de entendimento são encontrados na especificação (barata de corrigir),
   e não no código já gerado. A documentação também já nasce pronta para quem chega depois.

## Questão 2 — GitHub Spec Kit

| Etapa | Finalidade |
|-------|------------|
| **Constitution** | Define os princípios inegociáveis do projeto (arquitetura, padrões, restrições de tecnologia, qualidade). Funciona como as "regras da casa" que todas as etapas seguintes precisam respeitar. Gera `.specify/memory/constitution.md`. |
| **Specify** | Descreve *o que* será construído e *por quê*, sem detalhes de tecnologia: histórias de usuário priorizadas, requisitos funcionais, casos de borda e critérios de sucesso. Gera `specs/<feature>/spec.md`. |
| **Plan** | Decide *como* construir: linguagem, framework, estrutura de projetos, modelo de dados, contratos de API e decisões técnicas justificadas, conferindo tudo contra a constituição. Gera `plan.md`, `research.md`, `data-model.md`, `contracts/` e `quickstart.md`. |
| **Tasks** | Quebra o plano em tarefas pequenas, ordenadas e com caminho de arquivo, agrupadas por história de usuário e marcando o que pode rodar em paralelo. Gera `tasks.md`. |
| **Implement** | Executa as tarefas na ordem definida, gerando o código e marcando cada tarefa concluída. |

Além dessas, usamos **Clarify** (perguntas para eliminar ambiguidades da spec) e **Analyze**
(verificação de inconsistências entre constituição, spec, plano e tarefas antes de implementar).

**Por que definir princípios, requisitos e planejamento antes do código?** Porque a IA gera código
muito rápido, mas só acerta o que foi dito com clareza. Sem princípios, ela escolhe a arquitetura que
quiser; sem requisitos, inventa regras ou esquece algumas; sem plano, mistura responsabilidades e
cria dependências erradas entre camadas. Definindo tudo antes, o espaço de decisões da IA fica
limitado ao que realmente importa, o resultado é verificável e as correções acontecem nos documentos,
onde custam menos.

## Questão 3 — Arquitetura de software

| Camada | Responsabilidade | Neste projeto |
|--------|------------------|---------------|
| **Domínio** | Coração do sistema: entidades, regras de negócio e contratos (interfaces) que o domínio precisa. Não conhece banco, HTTP nem frameworks. Não depende de nenhuma outra camada. | `Filme` (valida título, diretor e ano; controla o `Id`), `DomainException`, `IFilmeRepository` |
| **Aplicação** | Orquestra os casos de uso: recebe DTOs, usa as entidades e os contratos do domínio, aplica regras que dependem de vários registros e devolve DTOs. Depende só do domínio. | `FilmeService` (cadastrar, listar, consultar, atualizar, excluir; regra de duplicidade), `FilmeRequestDto`, `FilmeResponseDto` |
| **Infraestrutura** | Implementa os detalhes técnicos definidos pelos contratos do domínio: persistência, acesso a serviços externos etc. Depende do domínio. | `FilmeRepository` com `List<Filme>` em memória, protegido por `lock` |
| **Apresentação (API)** | Porta de entrada: recebe requisições HTTP, converte para chamadas da aplicação, traduz resultados e erros em códigos HTTP e configura a injeção de dependência. Não contém regra de negócio. | `FilmesController`, `ExcecaoHandler` (ProblemDetails), `Program.cs` (DI e OpenAPI) |

**Repository Pattern:** a interface `IFilmeRepository` fica no domínio e descreve *o que* o domínio
precisa da persistência; a implementação fica na infraestrutura. Assim, a aplicação não sabe se os
dados estão numa lista, num banco ou num arquivo — trocar a lista por um banco exigiria apenas uma
nova classe na infraestrutura e uma linha no `Program.cs`.

**Como o SDD ajuda a IA a respeitar a arquitetura:** a constituição registra as regras de dependência
como princípios obrigatórios ("Domain não depende de nada", "controllers não acessam o repositório",
"a interface fica no domínio e a implementação na infraestrutura"). O plano traduz isso numa
estrutura de pastas e num diagrama de referências entre projetos, e cada tarefa diz exatamente em
qual arquivo e camada o código deve ficar. Na etapa Analyze, qualquer tarefa que fure essas regras
aparece como violação da constituição. Com isso, a IA não precisa "adivinhar" a arquitetura a cada
pedido: ela segue o mapa que já está escrito.

---

## Dificuldades encontradas

- **Ambiente sem .NET 10 SDK:** a máquina tinha apenas o .NET 8 e a instalação automática do SDK foi
  bloqueada. O código foi escrito para `net10.0`, conforme o enunciado, e validado compilando e
  rodando os testes numa cópia temporária ajustada para `net8.0` (trocando `System.Threading.Lock`
  por `object` e removendo o pacote OpenAPI, que só existe a partir do .NET 9). Os 27 testes de
  integração passaram; o teste do documento OpenAPI só roda com o .NET 10.
- **Nome dos comandos do Spec Kit:** na versão instalada (1.4.7) com a integração do Claude Code, os
  comandos são skills `/speckit-constitution`, `/speckit-specify` etc. (com hífen), e não
  `/speckit.constitution` como no roteiro.
- **Ambiguidades do enunciado:** não estava definido se espaços nas pontas deveriam ser removidos,
  qual o valor padrão de `Disponivel`, nem o que fazer com um `Id` enviado no corpo do PUT. As três
  decisões ficaram registradas na seção *Clarifications* da spec.

## Correções realizadas no código gerado

- **Atualização alterava o filme antes de checar duplicidade:** como o repositório em memória devolve
  a própria instância guardada na lista, chamar `filme.Atualizar(...)` antes da verificação de
  duplicidade deixava o filme modificado mesmo quando a resposta era 409. Corrigido validando os novos
  dados numa instância à parte e só alterando o filme gravado depois que todas as regras passam
  (coberto pelos testes `Put_invalido_retorna_400_e_nao_altera` e
  `Put_duplicando_outro_filme_retorna_409_e_nao_altera`).
- **Condição de corrida na duplicidade:** a verificação "existe?" e a gravação eram duas chamadas
  separadas ao repositório; duas requisições simultâneas podiam gravar o mesmo filme. Corrigido com um
  `lock` no `FilmeService` envolvendo verificar + gravar (teste
  `Post_concorrente_nao_grava_duplicado_nem_repete_id`).
- **Lacunas de teste apontadas pelo Analyze:** as decisões do Clarify não tinham teste; as tarefas
  T017 e T023 foram ampliadas antes da implementação.

## Utilizaria SDD em projetos futuros?

Sim. Mesmo num CRUD pequeno, o SDD revelou regras que passariam despercebidas num prompt único
(duplicidade na atualização, atomicidade com acesso concorrente, valor padrão de campos) e deixou um
histórico claro de cada decisão. O custo é escrever mais documentação no início, o que compensa em
projetos com mais de uma pessoa ou que vão evoluir. Para scripts descartáveis, o fluxo completo seria
excessivo; nesses casos usaria apenas uma especificação curta.
