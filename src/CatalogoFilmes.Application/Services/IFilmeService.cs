using CatalogoFilmes.Application.DTOs;

namespace CatalogoFilmes.Application.Services;

public interface IFilmeService
{
    IReadOnlyList<FilmeResponseDto> ObterTodos();
    FilmeResponseDto ObterPorId(int id);
    FilmeResponseDto Criar(FilmeRequestDto dto);
    void Atualizar(int id, FilmeRequestDto dto);
    void Remover(int id);
}
