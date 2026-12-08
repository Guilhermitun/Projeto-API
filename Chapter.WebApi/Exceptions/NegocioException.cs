namespace Chapter.WebApi.Exceptions;

public class NegocioException : Exception
{
    public NegocioException(string mensagem) : base(mensagem)
    {
    }
}
