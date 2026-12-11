namespace CatalogoFilmes.Domain.Exceptions;

/// <summary>Violação de uma regra de negócio da entidade (resulta em HTTP 400).</summary>
public class DomainException(string message) : Exception(message);
