using System.Net;
using System.Net.Http.Json;
using CatalogoFilmes.Application.DTOs;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CatalogoFilmes.Tests;

// xUnit cria uma instância por teste: cada teste tem sua própria aplicação e um catálogo vazio
public sealed class FilmesApiTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;
    private static readonly int AnoAtual = DateTime.Now.Year;

    public FilmesApiTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    private static object Filme(string? titulo = "Matrix", string? diretor = "Wachowski", int ano = 1999, bool disponivel = true) =>
        new { titulo, diretor, anoLancamento = ano, disponivel };

    private async Task<FilmeResponseDto> Cadastrar(object corpo)
    {
        var resposta = await _client.PostAsJsonAsync("/api/filmes", corpo);
        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        return (await resposta.Content.ReadFromJsonAsync<FilmeResponseDto>())!;
    }

    // US1 - Cadastrar

    [Fact]
    public async Task Post_valido_retorna_201_com_id_gerado_e_location()
    {
        var resposta = await _client.PostAsJsonAsync("/api/filmes", Filme());

        Assert.Equal(HttpStatusCode.Created, resposta.StatusCode);
        var filme = await resposta.Content.ReadFromJsonAsync<FilmeResponseDto>();
        Assert.Equal(1, filme!.Id);
        Assert.Equal("/api/filmes/1", resposta.Headers.Location!.AbsolutePath);
    }

    [Theory]
    [InlineData(null, "Wachowski")]
    [InlineData("", "Wachowski")]
    [InlineData("   ", "Wachowski")]
    [InlineData("Matrix", null)]
    [InlineData("Matrix", "   ")]
    public async Task Post_titulo_ou_diretor_vazio_retorna_400(string? titulo, string? diretor)
    {
        var resposta = await _client.PostAsJsonAsync("/api/filmes", Filme(titulo, diretor));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Empty((await _client.GetFromJsonAsync<List<FilmeResponseDto>>("/api/filmes"))!);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MaxValue)]
    public async Task Post_ano_invalido_retorna_400(int ano)
    {
        var resposta = await _client.PostAsJsonAsync("/api/filmes", Filme(ano: ano));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Post_ano_seguinte_retorna_400_e_ano_atual_e_aceito()
    {
        var futuro = await _client.PostAsJsonAsync("/api/filmes", Filme(ano: AnoAtual + 1));
        Assert.Equal(HttpStatusCode.BadRequest, futuro.StatusCode);

        await Cadastrar(Filme(ano: AnoAtual));
    }

    [Fact]
    public async Task Post_duplicado_ignorando_maiusculas_e_espacos_retorna_409()
    {
        await Cadastrar(Filme("Matrix", "Wachowski"));

        var resposta = await _client.PostAsJsonAsync("/api/filmes", Filme("  MATRIX ", "wachowski"));

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        Assert.Single((await _client.GetFromJsonAsync<List<FilmeResponseDto>>("/api/filmes"))!);
    }

    [Fact]
    public async Task Post_mesmo_titulo_com_outro_diretor_e_aceito()
    {
        await Cadastrar(Filme("Matrix", "Wachowski"));
        await Cadastrar(Filme("Matrix", "Outro Diretor"));
    }

    [Fact]
    public async Task Post_sem_disponivel_assume_true_e_remove_espacos()
    {
        var filme = await Cadastrar(new { titulo = "  Matrix  ", diretor = " Wachowski ", anoLancamento = 1999 });

        Assert.True(filme.Disponivel);
        Assert.Equal("Matrix", filme.Titulo);
        Assert.Equal("Wachowski", filme.Diretor);
    }

    [Fact]
    public async Task Post_json_malformado_retorna_400()
    {
        var resposta = await _client.PostAsync("/api/filmes",
            new StringContent("{ titulo: ", System.Text.Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Post_concorrente_nao_grava_duplicado_nem_repete_id()
    {
        var respostas = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => _client.PostAsJsonAsync("/api/filmes", Filme())));

        Assert.Single(respostas, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Equal(19, respostas.Count(r => r.StatusCode == HttpStatusCode.Conflict));

        var distintos = await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(i => _client.PostAsJsonAsync("/api/filmes", Filme($"Filme {i}"))));
        var ids = await Task.WhenAll(distintos.Select(r => r.Content.ReadFromJsonAsync<FilmeResponseDto>()));
        Assert.Equal(20, ids.Select(f => f!.Id).Distinct().Count());
    }

    // US2 - Listar e consultar

    [Fact]
    public async Task Get_lista_vazia_retorna_200_com_lista_vazia()
    {
        var resposta = await _client.GetAsync("/api/filmes");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Empty((await resposta.Content.ReadFromJsonAsync<List<FilmeResponseDto>>())!);
    }

    [Fact]
    public async Task Get_lista_retorna_todos_os_filmes()
    {
        await Cadastrar(Filme("Matrix"));
        await Cadastrar(Filme("Matrix Reloaded", ano: 2003));

        var filmes = await _client.GetFromJsonAsync<List<FilmeResponseDto>>("/api/filmes");

        Assert.Equal(2, filmes!.Count);
    }

    [Fact]
    public async Task Get_por_id_existente_retorna_200()
    {
        var criado = await Cadastrar(Filme());

        var filme = await _client.GetFromJsonAsync<FilmeResponseDto>($"/api/filmes/{criado.Id}");

        Assert.Equal(criado, filme);
    }

    [Fact]
    public async Task Get_por_id_inexistente_retorna_404()
    {
        var resposta = await _client.GetAsync("/api/filmes/999");
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    // US3 - Atualizar

    [Fact]
    public async Task Put_valido_retorna_204_e_mantem_id()
    {
        var criado = await Cadastrar(Filme());

        var resposta = await _client.PutAsJsonAsync($"/api/filmes/{criado.Id}", Filme("Matrix", "Wachowski", 1999, false));

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        var atualizado = await _client.GetFromJsonAsync<FilmeResponseDto>($"/api/filmes/{criado.Id}");
        Assert.Equal(criado with { Disponivel = false }, atualizado);
    }

    [Fact]
    public async Task Put_inexistente_retorna_404()
    {
        var resposta = await _client.PutAsJsonAsync("/api/filmes/999", Filme());
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    [Fact]
    public async Task Put_invalido_retorna_400_e_nao_altera()
    {
        var criado = await Cadastrar(Filme());

        var resposta = await _client.PutAsJsonAsync($"/api/filmes/{criado.Id}", Filme("Novo", "   "));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal(criado, await _client.GetFromJsonAsync<FilmeResponseDto>($"/api/filmes/{criado.Id}"));
    }

    [Fact]
    public async Task Put_duplicando_outro_filme_retorna_409_e_nao_altera()
    {
        await Cadastrar(Filme("Matrix", "Wachowski"));
        var outro = await Cadastrar(Filme("Duna", "Villeneuve", 2021));

        var resposta = await _client.PutAsJsonAsync($"/api/filmes/{outro.Id}", Filme("matrix", "WACHOWSKI"));

        Assert.Equal(HttpStatusCode.Conflict, resposta.StatusCode);
        Assert.Equal(outro, await _client.GetFromJsonAsync<FilmeResponseDto>($"/api/filmes/{outro.Id}"));
    }

    [Fact]
    public async Task Put_ignora_id_do_corpo()
    {
        var criado = await Cadastrar(Filme());

        var resposta = await _client.PutAsJsonAsync($"/api/filmes/{criado.Id}",
            new { id = 50, titulo = "Matrix", diretor = "Wachowski", anoLancamento = 1999, disponivel = true });

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/filmes/50")).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync($"/api/filmes/{criado.Id}")).StatusCode);
    }

    // US4 - Excluir

    [Fact]
    public async Task Delete_existente_retorna_204_e_depois_404()
    {
        var criado = await Cadastrar(Filme());

        var resposta = await _client.DeleteAsync($"/api/filmes/{criado.Id}");

        Assert.Equal(HttpStatusCode.NoContent, resposta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/filmes/{criado.Id}")).StatusCode);
    }

    [Fact]
    public async Task Delete_inexistente_retorna_404()
    {
        var resposta = await _client.DeleteAsync("/api/filmes/999");
        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
    }

    // Erros em ProblemDetails e documentação OpenAPI

    [Fact]
    public async Task Erro_retorna_problem_details()
    {
        var resposta = await _client.GetAsync("/api/filmes/999");
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
    }

    [Fact]
    public async Task OpenApi_publica_os_endpoints()
    {
        var documento = await _client.GetStringAsync("/openapi/v1.json");
        Assert.Contains("/api/filmes/{id}", documento);
    }
}
