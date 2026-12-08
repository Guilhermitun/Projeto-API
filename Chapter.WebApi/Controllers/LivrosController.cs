using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;
using Chapter.WebApi.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.WebApi.Controllers;

/// <summary>
/// Recursos REST para consulta e gerenciamento de livros.
/// </summary>
[Produces("application/json")]
[Route("api/[controller]")]
[ApiController]
public class LivrosController : ControllerBase
{
    private readonly ILivroRepository _livroRepository;

    public LivrosController(ILivroRepository livroRepository)
    {
        _livroRepository = livroRepository;
    }

    /// <summary>
    /// Lista todos os livros cadastrados.
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<Livro>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult Get()
    {
        return Ok(_livroRepository.Listar());
    }

    /// <summary>
    /// Busca um livro pelo identificador.
    /// </summary>
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Get(int id)
    {
        return Ok(_livroRepository.BuscarPorId(id));
    }

    /// <summary>
    /// Cadastra um novo livro. Requer usuário autenticado.
    /// </summary>
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(Livro), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Post([FromBody] LivroViewModel livroViewModel)
    {
        var livro = new Livro
        {
            Titulo = livroViewModel.Titulo,
            QuantidadePaginas = livroViewModel.QuantidadePaginas,
            Disponivel = livroViewModel.Disponivel
        };

        _livroRepository.Cadastrar(livro);

        return CreatedAtAction(nameof(Get), new { id = livro.Id }, livro);
    }

    /// <summary>
    /// Atualiza um livro existente. Requer usuário autenticado.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Put(int id, [FromBody] LivroViewModel livroViewModel)
    {
        var livro = new Livro
        {
            Titulo = livroViewModel.Titulo,
            QuantidadePaginas = livroViewModel.QuantidadePaginas,
            Disponivel = livroViewModel.Disponivel
        };

        _livroRepository.Atualizar(id, livro);
        return NoContent();
    }

    /// <summary>
    /// Remove um livro. Permitido apenas para administradores autenticados.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "1")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        _livroRepository.Deletar(id);
        return NoContent();
    }
}
