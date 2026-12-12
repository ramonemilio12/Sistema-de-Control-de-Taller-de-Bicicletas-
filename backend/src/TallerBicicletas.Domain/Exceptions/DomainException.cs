namespace TallerBicicletas.Domain.Exceptions;

/// <summary>
/// Excepción que representa la violación de una regla de negocio del dominio
/// (por ejemplo, una transición de estado no permitida).
/// La capa de Aplicación la traduce a un <c>ServiceResult</c> fallido con mensaje claro.
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message)
    {
    }

    public DomainException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
