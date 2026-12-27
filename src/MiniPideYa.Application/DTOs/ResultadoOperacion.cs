namespace MiniPideYa.Application.DTOs;

public sealed class ResultadoOperacion<T>
{
    public bool Exitoso { get; private init; }
    public T? Datos { get; private init; }
    public IReadOnlyList<string> Errores { get; private init; } = Array.Empty<string>();

    public static ResultadoOperacion<T> Ok(T datos) =>
        new() { Exitoso = true, Datos = datos };

    public static ResultadoOperacion<T> Fallo(params string[] errores) =>
        new() { Exitoso = false, Errores = errores };

    public static ResultadoOperacion<T> Fallo(IEnumerable<string> errores) =>
        new() { Exitoso = false, Errores = errores.ToList() };
}
