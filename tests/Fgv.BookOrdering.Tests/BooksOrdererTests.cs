using br.fgv;
using Xunit;

namespace Fgv.BookOrdering.Tests;

public sealed class BooksOrdererTests
{
    // Os livros seguem a numeração do enunciado.
    private static readonly Book[] Books =
    [
        new("Java How to Program", "Deitel & Deitel", 2007),
        new("Patterns of Enterprise Application Architecture", "Martin Fowler", 2002),
        new("Head First Design Patterns", "Elisabeth Freeman", 2004),
        new("Internet & World Wide Web: How to Program", "Deitel & Deitel", 2007)
    ];

    [Theory]
    [InlineData("title-asc.json", 3, 4, 1, 2)]
    [InlineData("author-asc-title-desc.json", 1, 4, 3, 2)]
    [InlineData("edition-desc-author-desc-title-asc.json", 4, 1, 3, 2)]
    public void OrdenaOsQuatroLivrosDoEnunciado(string file, int first, int second, int third, int fourth)
    {
        BooksOrderer sut = new ConfigurableBooksOrderer(Path.Combine(AppContext.BaseDirectory, "Fixtures", file));
        Book[] expected = [Books[first - 1], Books[second - 1], Books[third - 1], Books[fourth - 1]];

        var actual = sut.order(Books);

        Assert.Equal<Book>(expected, actual);
    }

    [Fact]
    public void ColecaoNulaLancaOrdenacaoException()
    {
        var sut = DefaultOrderer();

        Assert.Throws<OrdenacaoException>(() => sut.order(null));
    }

    [Fact]
    public void ColecaoVaziaRetornaColecaoVazia()
    {
        var sut = DefaultOrderer();

        Assert.Empty(sut.order(Array.Empty<Book>()));
    }

    [Fact]
    public void RegraPadraoDesempataTituloPeloAutor()
    {
        Book[] books = [new("Mesmo título", "Zélia", 2024), new("Mesmo título", "Ana", 2020)];

        Assert.Equal<Book>([books[1], books[0]], DefaultOrderer().order(books));
    }

    [Fact]
    public void EditarSomenteOArquivoMudaAOrdenacaoAoRecriarComponente()
    {
        using var config = new TemporaryConfiguration("""[{ "field": "title", "direction": "asc" }]""");
        BooksOrderer original = new ConfigurableBooksOrderer(config.Path);
        config.ReplaceContents("""[{ "field": "title", "direction": "desc" }]""");
        BooksOrderer afterEdit = new ConfigurableBooksOrderer(config.Path);

        Assert.Equal<Book>([Books[2], Books[3], Books[0], Books[1]], original.order(Books));
        Assert.Equal<Book>([Books[1], Books[0], Books[3], Books[2]], afterEdit.order(Books));
    }

    [Fact]
    public void EmpateCompletoPreservaOrdemEDuplicatasSemAlterarEntrada()
    {
        var first = new Book("Mesmo", "Ana", 2026);
        var second = new Book("mesmo", "Ana", 2026);
        var firstInResult = new Book("Antes", "Ana", 2026);
        Book[] input = [first, second, first, firstInResult];

        var result = DefaultOrderer().order(input);

        Assert.Collection(result, item => Assert.Same(firstInResult, item),
            item => Assert.Same(first, item), item => Assert.Same(second, item), item => Assert.Same(first, item));
        Assert.Equal<Book>([first, second, first, firstInResult], input);
        Assert.NotSame(input, result);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("null")]
    [InlineData("[null]")]
    [InlineData("[")]
    [InlineData("""[{ "field": "isbn", "direction": "asc" }]""")]
    [InlineData("""[{ "field": "title", "direction": "up" }]""")]
    [InlineData("""[{ "field": "title" }]""")]
    [InlineData("""[{ "field": "title", "direction": "asc", "ignored": true }]""")]
    [InlineData("""[{ "field": "title", "field": "authorName", "direction": "asc" }]""")]
    [InlineData("""[{ "field": "title", "direction": "asc" }, { "field": "title", "direction": "desc" }]""")]
    public void ConfiguracaoInvalidaFalhaAoCriarComponente(string json)
    {
        using var config = new TemporaryConfiguration(json);

        var error = Assert.Throws<InvalidDataException>(() => new ConfigurableBooksOrderer(config.Path));
        Assert.NotEmpty(error.Message);
    }

    [Fact]
    public void ConfiguracaoAusenteNaoUsaPadraoEmSilencio()
    {
        using var config = new TemporaryConfiguration("[]");

        Assert.Throws<FileNotFoundException>(() => new ConfigurableBooksOrderer(config.Path + ".missing"));
    }

    [Fact]
    public void EdicaoPrecedeAutorDescendenteQuePrecedeTituloAscendente()
    {
        var newer = new Book("Z", "Ana", 2025);
        var zByZoe = new Book("Z", "Zoe", 2024);
        var aByZoe = new Book("A", "Zoe", 2024);
        var aByAna = new Book("A", "Ana", 2024);
        BooksOrderer sut = new ConfigurableBooksOrderer(Path.Combine(
            AppContext.BaseDirectory, "Fixtures", "edition-desc-author-desc-title-asc.json"));

        Assert.Equal<Book>([newer, aByZoe, zByZoe, aByAna], sut.order([aByAna, zByZoe, aByZoe, newer]));
    }

    private static BooksOrderer DefaultOrderer() =>
        new ConfigurableBooksOrderer(Path.Combine(AppContext.BaseDirectory, "ordenacao.json"));

    private sealed class TemporaryConfiguration : IDisposable
    {
        public string Path { get; } = System.IO.Path.GetTempFileName();

        public TemporaryConfiguration(string json) => ReplaceContents(json);
        public void ReplaceContents(string json) => File.WriteAllText(Path, json);
        public void Dispose() => File.Delete(Path);
    }
}
