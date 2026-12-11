namespace CatalogoFilmes.Application.Exceptions;

/// <summary>Conflito com dados existentes, como duplicidade (resulta em HTTP 409).</summary>
public class ConflictException(string message) : Exception(message);
