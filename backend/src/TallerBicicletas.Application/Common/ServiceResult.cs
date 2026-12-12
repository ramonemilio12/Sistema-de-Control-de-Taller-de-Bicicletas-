namespace TallerBicicletas.Application.Common;

/// <summary>
/// Clasifica el resultado de una operación para que la capa API pueda
/// traducirlo al código HTTP correcto (RNF-01).
/// </summary>
public enum TipoResultado
{
    /// <summary>La operación se completó correctamente.</summary>
    Exito = 0,

    /// <summary>Los datos enviados no son válidos (HTTP 400).</summary>
    Validacion = 1,

    /// <summary>El recurso solicitado no existe (HTTP 404).</summary>
    NoEncontrado = 2,

    /// <summary>La operación choca con una regla de negocio o restricción de datos (HTTP 409).</summary>
    Conflicto = 3
}

/// <summary>
/// Resultado uniforme de una operación de la capa de aplicación (patrón
/// ServiceResult, RNF-03). Permite comunicar éxito o falla con mensajes
/// claros sin propagar excepciones hacia los controladores.
/// </summary>
public class ServiceResult
{
    public bool Exito { get; protected set; }

    public TipoResultado Tipo { get; protected set; }

    public string? Mensaje { get; protected set; }

    public IReadOnlyList<string> Errores { get; protected set; } = Array.Empty<string>();

    protected ServiceResult()
    {
    }

    /// <summary>Resultado exitoso, con un mensaje informativo opcional.</summary>
    public static ServiceResult Ok(string? mensaje = null)
        => new() { Exito = true, Tipo = TipoResultado.Exito, Mensaje = mensaje };

    /// <summary>Resultado fallido por datos no válidos.</summary>
    public static ServiceResult Falla(params string[] errores)
        => new() { Exito = false, Tipo = TipoResultado.Validacion, Errores = errores };

    /// <summary>Resultado fallido por datos no válidos.</summary>
    public static ServiceResult Falla(IEnumerable<string> errores)
        => new() { Exito = false, Tipo = TipoResultado.Validacion, Errores = errores.ToArray() };

    /// <summary>Resultado fallido porque el recurso no existe.</summary>
    public static ServiceResult NoEncontrado(string mensaje)
        => new() { Exito = false, Tipo = TipoResultado.NoEncontrado, Errores = new[] { mensaje } };

    /// <summary>Resultado fallido por una regla de negocio o restricción de datos.</summary>
    public static ServiceResult Conflicto(string mensaje)
        => new() { Exito = false, Tipo = TipoResultado.Conflicto, Errores = new[] { mensaje } };
}

/// <summary>
/// Resultado uniforme que además transporta un valor cuando la operación
/// fue exitosa (por ejemplo, el cliente creado o la lista de reparaciones).
/// </summary>
/// <typeparam name="T">Tipo del valor devuelto.</typeparam>
public class ServiceResult<T> : ServiceResult
{
    public T? Valor { get; private set; }

    /// <summary>Resultado exitoso que transporta el valor solicitado.</summary>
    public static ServiceResult<T> Ok(T valor, string? mensaje = null)
        => new() { Exito = true, Tipo = TipoResultado.Exito, Valor = valor, Mensaje = mensaje };

    /// <summary>Resultado fallido por datos no válidos.</summary>
    public new static ServiceResult<T> Falla(params string[] errores)
        => new() { Exito = false, Tipo = TipoResultado.Validacion, Errores = errores };

    /// <summary>Resultado fallido por datos no válidos.</summary>
    public new static ServiceResult<T> Falla(IEnumerable<string> errores)
        => new() { Exito = false, Tipo = TipoResultado.Validacion, Errores = errores.ToArray() };

    /// <summary>Resultado fallido porque el recurso no existe.</summary>
    public new static ServiceResult<T> NoEncontrado(string mensaje)
        => new() { Exito = false, Tipo = TipoResultado.NoEncontrado, Errores = new[] { mensaje } };

    /// <summary>Resultado fallido por una regla de negocio o restricción de datos.</summary>
    public new static ServiceResult<T> Conflicto(string mensaje)
        => new() { Exito = false, Tipo = TipoResultado.Conflicto, Errores = new[] { mensaje } };
}
