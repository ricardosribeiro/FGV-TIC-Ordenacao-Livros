namespace br.fgv;

// A implementação define os critérios de ordenação.
public interface BooksOrderer
{
    // Devolve uma nova lista ordenada e preserva a sequência original.
    // - Uma coleção vazia produz uma lista vazia.
    // - Uma coleção nula gera OrdenacaoException.
    IReadOnlyList<Book> order(IEnumerable<Book>? books);
}
