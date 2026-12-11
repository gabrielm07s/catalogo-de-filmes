using CatalogoFilmes.Domain.Entities;

namespace CatalogoFilmes.Application.DTOs;

public record FilmeResponseDto(int Id, string Titulo, string Diretor, int AnoLancamento, bool Disponivel)
{
    public static FilmeResponseDto DeEntidade(Filme filme) =>
        new(filme.Id, filme.Titulo, filme.Diretor, filme.AnoLancamento, filme.Disponivel);
}
