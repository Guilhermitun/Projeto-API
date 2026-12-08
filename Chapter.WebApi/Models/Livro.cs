namespace Chapter.WebApi.Models;

/// <summary>
/// Representa um livro gerenciado pelo aplicativo Chapter.
/// </summary>
public class Livro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int? QuantidadePaginas { get; set; }

    public bool Disponivel { get; set; }
}
