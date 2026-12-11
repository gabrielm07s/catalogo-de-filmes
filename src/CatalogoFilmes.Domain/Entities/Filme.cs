using CatalogoFilmes.Domain.Exceptions;

namespace CatalogoFilmes.Domain.Entities;

public class Filme
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Diretor { get; private set; }
    public int AnoLancamento { get; private set; }
    public bool Disponivel { get; private set; }

    public Filme(string? titulo, string? diretor, int anoLancamento, bool disponivel)
    {
        (Titulo, Diretor) = Validar(titulo, diretor, anoLancamento);
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
    }

    public void Atualizar(string? titulo, string? diretor, int anoLancamento, bool disponivel)
    {
        // valida tudo antes de alterar qualquer campo, para nunca deixar a entidade pela metade
        (Titulo, Diretor) = Validar(titulo, diretor, anoLancamento);
        AnoLancamento = anoLancamento;
        Disponivel = disponivel;
    }

    /// <summary>Atribuído uma única vez pelo repositório; o Id nunca muda depois disso.</summary>
    public void DefinirId(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("O identificador do filme já foi definido.");
        Id = id;
    }

    private static (string Titulo, string Diretor) Validar(string? titulo, string? diretor, int anoLancamento)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new DomainException("O título é obrigatório.");
        if (string.IsNullOrWhiteSpace(diretor))
            throw new DomainException("O diretor é obrigatório.");

        var anoAtual = DateTime.Now.Year;
        if (anoLancamento <= 0 || anoLancamento > anoAtual)
            throw new DomainException($"O ano de lançamento deve estar entre 1 e {anoAtual}.");

        return (titulo.Trim(), diretor.Trim());
    }
}
