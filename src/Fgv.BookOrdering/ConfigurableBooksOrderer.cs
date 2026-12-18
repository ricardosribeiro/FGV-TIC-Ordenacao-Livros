using System.Text.Json;
using System.Text.Json.Serialization;

namespace br.fgv;

// Cada instância usa as regras do JSON lidas na sua criação.
public sealed class ConfigurableBooksOrderer : BooksOrderer
{
    // Título e autor ignoram diferenças de maiúsculas e minúsculas em qualquer cultura.
    private static readonly StringComparer TextComparer = StringComparer.OrdinalIgnoreCase;

    // A ordem do JSON define a prioridade dos critérios.
    private readonly Comparison<Book>[] rules;

    // Exige ao menos um critério e rejeita campos repetidos.
    // JSON ou regras inválidos geram InvalidDataException.
    public ConfigurableBooksOrderer(string configurationPath)
    {
        var definitions = ReadRules(configurationPath);
        var fields = new HashSet<string>();
        rules = new Comparison<Book>[definitions.Length];

        for (var i = 0; i < definitions.Length; i++)
        {
            var definition = definitions[i];
            var descending = definition?.Direction switch
            {
                "asc" => false,
                "desc" => true,
                _ => throw new InvalidDataException($"Regra {i + 1}: direction deve ser asc ou desc.")
            };
            var field = definition?.Field;
            Comparison<Book> compare = field switch
            {
                "title" => (first, second) => TextComparer.Compare(first.title, second.title),
                "authorName" => (first, second) => TextComparer.Compare(first.authorName, second.authorName),
                "editionYear" => (first, second) => first.editionYear.CompareTo(second.editionYear),
                _ => throw new InvalidDataException($"Regra {i + 1}: campo de ordenação inválido.")
            };

            if (!fields.Add(field))
                throw new InvalidDataException($"Regra {i + 1}: campo repetido: {field}.");

            rules[i] = descending ? (first, second) => compare(second, first) : compare;
        }
    }

    // Livros empatados em todos os critérios mantêm a ordem de entrada.
    public IReadOnlyList<Book> order(IEnumerable<Book>? books)
    {
        if (books is null)
            throw new OrdenacaoException("A coleção de livros não pode ser nula.");

        var ordered = books.Order(Comparer<Book>.Create(CompareBooks));
        return Array.AsReadOnly(ordered.ToArray());
    }

    // Só consulta o próximo critério quando os livros empatam no atual.
    private int CompareBooks(Book first, Book second)
    {
        foreach (var compare in rules)
        {
            var result = compare(first, second);
            if (result != 0)
                return result;
        }
        return 0;
    }

    // Erros de leitura do arquivo chegam diretamente ao chamador.
    private static RuleDefinition?[] ReadRules(string configurationPath)
    {
        using var stream = File.OpenRead(configurationPath);
        try
        {
            var definitions = JsonSerializer.Deserialize<RuleDefinition?[]>(stream, new JsonSerializerOptions
            {
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                AllowDuplicateProperties = false
            });
            if (definitions is null || definitions.Length == 0)
                throw new InvalidDataException("Informe pelo menos uma regra de ordenação.");

            return definitions;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"JSON de ordenação inválido: {configurationPath}.", ex);
        }
    }

    // Representa uma regra do JSON antes da validação.
    private sealed record RuleDefinition(
        [property: JsonPropertyName("field")] string? Field,
        [property: JsonPropertyName("direction")] string? Direction);
}
