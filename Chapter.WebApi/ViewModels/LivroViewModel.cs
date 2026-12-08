using System.ComponentModel.DataAnnotations;

namespace Chapter.WebApi.ViewModels;

/// <summary>
/// Dados de cadastro ou atualização de livro.
/// </summary>
public class LivroViewModel
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    [StringLength(150, ErrorMessage = "O título deve ter no máximo 150 caracteres.")]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, 20000, ErrorMessage = "A quantidade de páginas deve ser maior que zero.")]
    public int? QuantidadePaginas { get; set; }

    public bool Disponivel { get; set; } = true;
}
