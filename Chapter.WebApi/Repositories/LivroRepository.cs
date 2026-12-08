using Chapter.WebApi.Contexts;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories;

public class LivroRepository : ILivroRepository
{
    private readonly ChapterContext _contexto;

    public LivroRepository(ChapterContext contexto)
    {
        _contexto = contexto;
    }

    public List<Livro> Listar()
    {
        return _contexto.Livros.OrderBy(livro => livro.Id).ToList();
    }

    public Livro BuscarPorId(int id)
    {
        var livro = _contexto.Livros.Find(id);

        if (livro is null)
        {
            throw new NaoEncontradoException($"Livro com id {id} não foi encontrado.");
        }

        return livro;
    }

    public void Cadastrar(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
        {
            throw new NegocioException("O título do livro é obrigatório.");
        }

        _contexto.Livros.Add(livro);
        _contexto.SaveChanges();
    }

    public void Atualizar(int id, Livro livro)
    {
        var cadastrado = BuscarPorId(id);

        cadastrado.Titulo = livro.Titulo;
        cadastrado.QuantidadePaginas = livro.QuantidadePaginas;
        cadastrado.Disponivel = livro.Disponivel;

        _contexto.Livros.Update(cadastrado);
        _contexto.SaveChanges();
    }

    public void Deletar(int id)
    {
        var livro = BuscarPorId(id);
        _contexto.Livros.Remove(livro);
        _contexto.SaveChanges();
    }
}
