namespace br.fgv;

// Cada atributo do livro pode ser usado como critério de ordenação.
public sealed record Book(string title, string authorName, int editionYear);
