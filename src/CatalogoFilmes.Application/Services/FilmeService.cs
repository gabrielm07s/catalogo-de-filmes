using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Entities;
using CatalogoFilmes.Domain.Repositories;

namespace CatalogoFilmes.Application.Services;

public class FilmeService(IFilmeRepository repository) : IFilmeService
{
    // "verificar duplicidade + gravar" precisa ser atômico entre requisições simultâneas
    private static readonly Lock Escrita = new();

    public IReadOnlyList<FilmeResponseDto> ObterTodos() =>
        repository.ObterTodos().Select(FilmeResponseDto.DeEntidade).ToList();

    public FilmeResponseDto ObterPorId(int id) =>
        FilmeResponseDto.DeEntidade(BuscarOuFalhar(id));

    public FilmeResponseDto Criar(FilmeRequestDto dto)
    {
        var filme = new Filme(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);

        lock (Escrita)
        {
            GarantirUnico(filme.Titulo, filme.Diretor, ignorarId: null);
            repository.Adicionar(filme);
        }

        return FilmeResponseDto.DeEntidade(filme);
    }

    public void Atualizar(int id, FilmeRequestDto dto)
    {
        lock (Escrita)
        {
            var filme = BuscarOuFalhar(id);

            // valida e normaliza numa instância à parte: o filme gravado só muda se tudo passar
            var novosDados = new Filme(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);
            GarantirUnico(novosDados.Titulo, novosDados.Diretor, ignorarId: id);

            filme.Atualizar(dto.Titulo, dto.Diretor, dto.AnoLancamento, dto.Disponivel);
            repository.Atualizar(filme);
        }
    }

    public void Remover(int id)
    {
        if (!repository.Remover(id))
            throw new NotFoundException($"Filme {id} não encontrado.");
    }

    private Filme BuscarOuFalhar(int id) =>
        repository.ObterPorId(id) ?? throw new NotFoundException($"Filme {id} não encontrado.");

    private void GarantirUnico(string titulo, string diretor, int? ignorarId)
    {
        if (repository.ExisteComTituloEDiretor(titulo, diretor, ignorarId))
            throw new ConflictException($"Já existe o filme '{titulo}' do diretor '{diretor}'.");
    }
}
