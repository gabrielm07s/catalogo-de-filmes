using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Infrastructure.Repositories;

/// <summary>
/// Repositório em memória. Registrado como Singleton para manter os dados entre requisições;
/// os dados se perdem ao reiniciar a aplicação.
/// </summary>
public class FilmeRepository : IFilmeRepository
{
    private readonly List<Filme> _filmes = [];
    private readonly Lock _lock = new();
    private int _ultimoId;

    public IReadOnlyList<Filme> ObterTodos()
    {
        lock (_lock) return _filmes.ToList();
    }

    public Filme? ObterPorId(int id)
    {
        lock (_lock) return _filmes.FirstOrDefault(f => f.Id == id);
    }

    public bool ExisteComTituloEDiretor(string titulo, string diretor, int? ignorarId = null)
    {
        lock (_lock)
            return _filmes.Any(f =>
                f.Id != ignorarId &&
                string.Equals(f.Titulo, titulo, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(f.Diretor, diretor, StringComparison.OrdinalIgnoreCase));
    }

    public void Adicionar(Filme filme)
    {
        lock (_lock)
        {
            filme.DefinirId(++_ultimoId);
            _filmes.Add(filme);
        }
    }

    public void Atualizar(Filme filme)
    {
        lock (_lock)
        {
            var indice = _filmes.FindIndex(f => f.Id == filme.Id);
            if (indice >= 0) _filmes[indice] = filme;
        }
    }

    public bool Remover(int id)
    {
        lock (_lock) return _filmes.RemoveAll(f => f.Id == id) > 0;
    }
}
