# Data Model: Catálogo de Filmes

## Entidade `Filme` (Domain)

| Atributo | Tipo | Regras |
|----------|------|--------|
| `Id` | `int` | Gerado pelo repositório (sequencial a partir de 1), atribuído uma única vez, nunca reutilizado |
| `Titulo` | `string` | Obrigatório; não pode ser vazio nem só espaços; gravado sem espaços nas pontas |
| `Diretor` | `string` | Obrigatório; não pode ser vazio nem só espaços; gravado sem espaços nas pontas |
| `AnoLancamento` | `int` | `1 ≤ AnoLancamento ≤ ano atual` |
| `Disponivel` | `bool` | Padrão `true` quando omitido na entrada |

**Unicidade**: não podem existir dois filmes com o mesmo par (`Titulo`, `Diretor`) comparado com
`StringComparison.OrdinalIgnoreCase`. Na atualização, o próprio filme é ignorado na comparação.

**Comportamentos**:

- `Filme(titulo, diretor, anoLancamento, disponivel)`: valida e cria (sem `Id`).
- `Atualizar(titulo, diretor, anoLancamento, disponivel)`: valida tudo antes de alterar qualquer campo.
- `DefinirId(id)`: usado pelo repositório; lança `InvalidOperationException` se o `Id` já foi definido.

## Contrato `IFilmeRepository` (Domain)

| Método | Descrição |
|--------|-----------|
| `IReadOnlyList<Filme> ObterTodos()` | Cópia da lista atual |
| `Filme? ObterPorId(int id)` | Filme ou `null` |
| `bool ExisteComTituloEDiretor(string titulo, string diretor, int? ignorarId = null)` | Verificação de duplicidade |
| `void Adicionar(Filme filme)` | Gera o `Id` e grava |
| `void Atualizar(Filme filme)` | Substitui o filme de mesmo `Id` |
| `bool Remover(int id)` | `false` se não existir |

## DTOs (Application)

- `FilmeRequestDto`: `Titulo` (`string?`), `Diretor` (`string?`), `AnoLancamento` (`int`), `Disponivel` (`bool`, padrão `true`). Sem `Id`.
- `FilmeResponseDto`: `Id`, `Titulo`, `Diretor`, `AnoLancamento`, `Disponivel`.

## Transições de estado

Não há ciclo de vida além de criado → (atualizado)* → excluído. `Disponivel` é um simples indicador.
