namespace CatalogoFilmes.Application.Exceptions;

/// <summary>Recurso inexistente (resulta em HTTP 404).</summary>
public class NotFoundException(string message) : Exception(message);
