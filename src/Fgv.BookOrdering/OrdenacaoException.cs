namespace br.fgv;

// Indica que o cliente passou uma coleção nula.
public sealed class OrdenacaoException : Exception
{
    public OrdenacaoException(string message) : base(message) { }
}
