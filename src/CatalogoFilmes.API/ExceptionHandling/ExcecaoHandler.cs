using CatalogoFilmes.Application.Exceptions;
using CatalogoFilmes.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoFilmes.API.ExceptionHandling;

/// <summary>Converte as exceções de negócio em respostas ProblemDetails com o status HTTP da spec.</summary>
public class ExcecaoHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, titulo) = exception switch
        {
            DomainException => (StatusCodes.Status400BadRequest, "Dados inválidos"),
            NotFoundException => (StatusCodes.Status404NotFound, "Recurso não encontrado"),
            ConflictException => (StatusCodes.Status409Conflict, "Conflito"),
            _ => (0, null)
        };

        if (status == 0) return false; // erro inesperado: segue para o tratamento padrão (500)

        context.Response.StatusCode = status;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = new ProblemDetails { Status = status, Title = titulo, Detail = exception.Message }
        });
    }
}
