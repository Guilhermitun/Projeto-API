using Chapter.WebApi.Contexts;
using Chapter.WebApi.Exceptions;
using Chapter.WebApi.Interfaces;
using Chapter.WebApi.Models;

namespace Chapter.WebApi.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly ChapterContext _contexto;

    public UsuarioRepository(ChapterContext contexto)
    {
        _contexto = contexto;
    }

    public Usuario? BuscarPorEmail(string email)
    {
        return _contexto.Usuarios.FirstOrDefault(usuario => usuario.Email == email);
    }

    public Usuario Login(string email, string senha)
    {
        var usuario = BuscarPorEmail(email);

        if (usuario is null || !SenhaConfere(senha, usuario.Senha))
        {
            throw new UnauthorizedAccessException("E-mail ou senha inválidos.");
        }

        return usuario;
    }

    private static bool SenhaConfere(string senhaInformada, string senhaArmazenada)
    {
        if (senhaArmazenada.StartsWith("$2", StringComparison.Ordinal))
        {
            return BCrypt.Net.BCrypt.Verify(senhaInformada, senhaArmazenada);
        }

        return senhaArmazenada == senhaInformada;
    }

    public static string CriptografarSenha(string senha)
    {
        return BCrypt.Net.BCrypt.HashPassword(senha);
    }
}
