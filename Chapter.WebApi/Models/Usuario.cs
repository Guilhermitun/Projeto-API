namespace Chapter.WebApi.Models;

/// <summary>
/// Representa um usuário autenticável da API.
/// Tipo 0 = comum; Tipo 1 = administrador.
/// </summary>
public class Usuario
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Senha { get; set; } = string.Empty;

    public int Tipo { get; set; }
}
