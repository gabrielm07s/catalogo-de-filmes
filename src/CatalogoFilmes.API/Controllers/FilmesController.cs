using CatalogoFilmes.Application.DTOs;
using CatalogoFilmes.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.Controllers;

[ApiController]
[Route("api/filmes")]
[Produces("application/json")]
public class FilmesController(IFilmeService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<FilmeResponseDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<FilmeResponseDto>> Listar() => Ok(service.ObterTodos());

    [HttpGet("{id:int}")]
    [ProducesResponseType<FilmeResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<FilmeResponseDto> ObterPorId(int id) => Ok(service.ObterPorId(id));

    [HttpPost]
    [ProducesResponseType<FilmeResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public ActionResult<FilmeResponseDto> Criar(FilmeRequestDto dto)
    {
        var criado = service.Criar(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Atualizar(int id, FilmeRequestDto dto)
    {
        service.Atualizar(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public IActionResult Remover(int id)
    {
        service.Remover(id);
        return NoContent();
    }
}
