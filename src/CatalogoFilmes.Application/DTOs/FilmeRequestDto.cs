namespace CatalogoFilmes.Application.DTOs;

/// <summary>Dados de entrada para cadastrar ou atualizar um filme. Não contém Id: ele vem da rota.</summary>
public record FilmeRequestDto
{
    public string? Titulo { get; init; }
    public string? Diretor { get; init; }
    public int AnoLancamento { get; init; }
    public bool Disponivel { get; init; } = true;
}
