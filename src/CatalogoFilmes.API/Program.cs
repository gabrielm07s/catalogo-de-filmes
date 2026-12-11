using CatalogoFilmes.API.ExceptionHandling;
using CatalogoFilmes.Application.Services;
using CatalogoFilmes.Domain.Repositories;
using CatalogoFilmes.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ExcecaoHandler>();

// Singleton: a lista em memória precisa sobreviver entre requisições
builder.Services.AddSingleton<IFilmeRepository, FilmeRepository>();
builder.Services.AddScoped<IFilmeService, FilmeService>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.MapControllers();

app.Run();

public partial class Program;
