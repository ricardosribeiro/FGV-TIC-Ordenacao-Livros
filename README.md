# Serviço de ordenação de livros

Componente C# que recebe uma coleção de livros em memória e devolve outra, ordenada pelas regras de um arquivo JSON. Não há tela, servidor HTTP ou banco de dados. O JSON contém apenas configuração, nunca o catálogo.

## Executar os testes

Na raiz do repositório, com o **SDK .NET 10**:

```sh
dotnet test -c Release
```

Os pacotes usados apenas pelo projeto de testes também estão incluídos em `vendor/nuget`. Para restaurar sem rede:

```sh
dotnet restore --configfile NuGet.Offline.Config --locked-mode
dotnet test -c Release --no-restore
```

## Usar a biblioteca

Execute este trecho a partir da raiz ou passe o caminho absoluto do JSON:

```csharp
using br.fgv;

BooksOrderer orderer = new ConfigurableBooksOrderer("config/ordenacao.json");
IReadOnlyList<Book> resultado = orderer.order(new[]
{
    new Book("Java How to Program", "Deitel & Deitel", 2007),
    new Book("Head First Design Patterns", "Elisabeth Freeman", 2004)
});
```

Cada regra tem um campo (`title`, `authorName` ou `editionYear`) e direção (`asc` ou `desc`). A primeira regra define a ordem principal; as demais desempatam. O arquivo fornecido começa pelo título e desempata pelo autor, ambos crescentes. Para trocar as regras, edite o JSON e crie outra instância do componente: não é preciso recompilar.

## Projeto e testes

O [documento de projeto](docs/projeto.md) explica as escolhas de implementação e inclui o [diagrama UML](docs/image.png). A suíte cobre os cinco casos da FGV e os limites relevantes da configuração e da ordenação.
