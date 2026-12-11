# Feature Specification: Catálogo de Filmes

**Feature Branch**: `feat/catalogo-filmes-sdd`

**Created**: 2026-12-10

**Status**: Draft

**Input**: User description: "Desenvolva um sistema de gerenciamento de filmes de um catálogo. Considere todos os atributos, operações e regras de negócio da seção 3 do enunciado (entidade Filme com Id, Titulo, Diretor, AnoLancamento e Disponivel; cadastrar, listar, consultar por identificador, atualizar e excluir). Defina requisitos funcionais, histórias de usuário e critérios de aceitação. Não inclua avaliações, usuários ou autenticação."

## Clarifications

### Session 2026-12-10

- Q: Espaços no início/fim de Titulo e Diretor devem ser removidos? → A: Sim. São removidos antes de gravar e antes da comparação de duplicidade.
- Q: Qual o valor padrão de `Disponivel` quando omitido no cadastro ou na atualização? → A: `true` (filme disponível).
- Q: Corpo da atualização com `Id` diferente do da rota? → A: O `Id` vem somente da rota; os DTOs de entrada não possuem `Id`, então qualquer `Id` no corpo é ignorado e o identificador nunca muda.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Cadastrar filme (Priority: P1)

Como gestor do catálogo, quero cadastrar um filme informando título, diretor, ano de lançamento e
disponibilidade, para que ele passe a fazer parte do catálogo.

**Why this priority**: sem cadastro não existe catálogo; todas as demais operações dependem dele.

**Independent Test**: enviar um filme válido e verificar que a resposta é 201 com o filme criado,
contendo um identificador gerado pelo sistema.

**Acceptance Scenarios**:

1. **Given** um catálogo qualquer, **When** cadastro um filme com dados válidos, **Then** recebo
   201 Created, o filme com um `Id` gerado e o endereço do novo recurso.
2. **Given** um catálogo qualquer, **When** cadastro um filme com título ou diretor vazio ou só com
   espaços, **Then** recebo 400 Bad Request e nada é gravado.
3. **Given** um catálogo qualquer, **When** cadastro um filme com ano de lançamento menor ou igual a
   zero ou maior que o ano atual, **Then** recebo 400 Bad Request e nada é gravado.
4. **Given** um filme "Matrix" do diretor "Wachowski" já cadastrado, **When** cadastro "MATRIX" do
   diretor "wachowski", **Then** recebo 409 Conflict e nada é gravado.

---

### User Story 2 - Listar e consultar filmes (Priority: P1)

Como gestor do catálogo, quero listar todos os filmes e consultar um filme pelo identificador, para
conhecer o conteúdo do catálogo.

**Why this priority**: é a forma de verificar o resultado do cadastro e de usar o catálogo.

**Independent Test**: cadastrar filmes e verificar que a listagem e a consulta por `Id` os retornam.

**Acceptance Scenarios**:

1. **Given** um catálogo vazio, **When** listo os filmes, **Then** recebo 200 OK com lista vazia.
2. **Given** um catálogo com filmes, **When** listo os filmes, **Then** recebo 200 OK com todos eles.
3. **Given** um filme cadastrado, **When** consulto pelo seu `Id`, **Then** recebo 200 OK com o filme.
4. **Given** um `Id` inexistente, **When** consulto por ele, **Then** recebo 404 Not Found.

---

### User Story 3 - Atualizar filme (Priority: P2)

Como gestor do catálogo, quero alterar os dados de um filme existente (por exemplo, marcar como
indisponível), mantendo o mesmo identificador.

**Why this priority**: necessário para manter o catálogo correto, mas depende do cadastro.

**Independent Test**: cadastrar um filme, atualizá-lo e consultar para ver os novos dados.

**Acceptance Scenarios**:

1. **Given** um filme cadastrado, **When** envio dados válidos para o seu `Id`, **Then** recebo
   204 No Content e a consulta mostra os novos dados com o mesmo `Id`.
2. **Given** um `Id` inexistente, **When** tento atualizá-lo, **Then** recebo 404 Not Found.
3. **Given** um filme cadastrado, **When** envio dados inválidos, **Then** recebo 400 Bad Request e
   o filme não muda.
4. **Given** os filmes A e B cadastrados, **When** atualizo B com o mesmo título e diretor de A
   (ignorando maiúsculas/minúsculas), **Then** recebo 409 Conflict e B não muda.
5. **Given** um filme cadastrado, **When** atualizo apenas a disponibilidade mantendo título e
   diretor, **Then** recebo 204 (o próprio filme não conta como duplicado).

---

### User Story 4 - Excluir filme (Priority: P3)

Como gestor do catálogo, quero excluir um filme que não faz mais parte do catálogo.

**Why this priority**: operação de manutenção, menos frequente.

**Independent Test**: cadastrar um filme, excluí-lo e verificar que a consulta retorna 404.

**Acceptance Scenarios**:

1. **Given** um filme cadastrado, **When** excluo pelo `Id`, **Then** recebo 204 No Content e a
   consulta posterior retorna 404.
2. **Given** um `Id` inexistente, **When** tento excluí-lo, **Then** recebo 404 Not Found.

---

### Edge Cases

- Título ou diretor com espaços no início/fim: os espaços são removidos antes de gravar e de comparar duplicidade (" Matrix " e "matrix" são o mesmo título).
- Campo `Disponivel` omitido: assume `true`.
- Corpo da atualização contendo um `Id`: ignorado; vale apenas o `Id` da rota.
- Ano de lançamento igual ao ano atual: aceito (limite inclusivo).
- Requisições simultâneas de cadastro: os dados não podem ser corrompidos e os `Id` não podem se repetir.
- Corpo da requisição ausente ou com JSON malformado: 400 Bad Request.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: O sistema MUST permitir cadastrar um filme com Titulo, Diretor, AnoLancamento e Disponivel.
- **FR-002**: O sistema MUST gerar automaticamente um `Id` inteiro único e sequencial para cada filme cadastrado.
- **FR-003**: O sistema MUST impedir a alteração do `Id` de um filme existente; o `Id` é lido apenas da rota e não faz parte dos dados de entrada.
- **FR-004**: O sistema MUST permitir listar todos os filmes; sem registros, retorna lista vazia com 200.
- **FR-005**: O sistema MUST permitir consultar um filme pelo `Id`.
- **FR-006**: O sistema MUST permitir atualizar Titulo, Diretor, AnoLancamento e Disponivel de um filme existente.
- **FR-007**: O sistema MUST permitir excluir um filme pelo `Id`.
- **FR-008**: O sistema MUST rejeitar com 400 Titulo ou Diretor ausente, vazio ou composto apenas por espaços, e MUST remover espaços do início e do fim antes de gravar.
- **FR-015**: Quando `Disponivel` não for informado, o sistema MUST assumir `true`.
- **FR-009**: O sistema MUST rejeitar com 400 AnoLancamento menor ou igual a zero ou maior que o ano corrente.
- **FR-010**: O sistema MUST rejeitar com 409 cadastro ou atualização que resulte em dois filmes com o mesmo Titulo e Diretor, comparados sem diferenciar maiúsculas e minúsculas.
- **FR-011**: O sistema MUST responder 404 para consulta, atualização ou exclusão de `Id` inexistente.
- **FR-012**: O sistema MUST manter os dados entre requisições enquanto estiver em execução; a perda dos dados ao reiniciar é aceitável.
- **FR-013**: As respostas de erro MUST informar o motivo em formato padronizado.
- **FR-014**: O sistema MUST publicar a documentação da API em formato OpenAPI.

### Key Entities

- **Filme**: item do catálogo. Atributos: `Id` (inteiro, gerado pelo sistema, imutável), `Titulo`
  (texto obrigatório), `Diretor` (texto obrigatório), `AnoLancamento` (inteiro entre 1 e o ano
  corrente), `Disponivel` (indicador verdadeiro/falso). Unicidade: par (Titulo, Diretor) sem
  diferenciar maiúsculas e minúsculas.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% dos cenários de aceitação acima retornam o código HTTP especificado.
- **SC-002**: Nenhuma entrada inválida ou duplicada é gravada no catálogo.
- **SC-003**: Um filme cadastrado continua disponível em consultas posteriores enquanto a aplicação estiver em execução.
- **SC-004**: Um desenvolvedor novo consegue executar a API e acessar a documentação seguindo apenas o README, em menos de 5 minutos.

## Assumptions

- Um único tipo de usuário (gestor do catálogo), sem autenticação.
- Fora do escopo: avaliações, usuários, paginação, filtros de busca, interface gráfica.
- "Ano atual" é o ano do relógio do servidor no momento da requisição.
- Os `Id` excluídos não são reutilizados.
