using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Domain.Repositories;

public interface IFilmeRepository
{
    IReadOnlyList<Filme> ObterTodos();
    Filme? ObterPorId(int id);
    bool ExisteComTituloEDiretor(string titulo, string diretor, int? ignorarId = null);
    void Adicionar(Filme filme);
    void Atualizar(Filme filme);
    bool Remover(int id);
}
