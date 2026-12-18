# Projeto do componente

![Diagrama de classes](image.png)

**Contrato.** `br.fgv.BooksOrderer.order(books)` segue os identificadores da imagem UML fornecida. O PDF de testes usa o nome OrdenacaoLivros em prosa; adotei BooksOrderer por ser o identificador explícito na imagem. A entrada aceita uma sequência de livros e o retorno é uma lista materializada, somente para leitura. `Book` é um registro imutável. A coleção original não muda. Entrada nula lança `OrdenacaoException`; entrada vazia retorna uma lista vazia.

**Configuração.** A implementação lê o JSON uma vez, no construtor, e valida os campos e as direções. Isso mantém o contrato de ordenação livre de parâmetros de configuração e permite reusar a mesma instância. Não há atualização automática do arquivo: uma edição vale para instâncias novas. Arquivo ausente gera erro de leitura; JSON ou regras inválidos geram `InvalidDataException`, sem cair silenciosamente no padrão. Optei por permitir só os três campos da avaliação, em vez de aceitar propriedades arbitrárias por reflexão.

**Ordenação.** O método `Order` do LINQ ordena a coleção. Ao comparar dois livros, o componente percorre os critérios na ordem do JSON e usa o primeiro que distinguir os livros. Para um critério decrescente, compara os dois livros em ordem inversa. O ano é comparado como número. Título e autor usam `OrdinalIgnoreCase`, que ignora diferenças entre maiúsculas e minúsculas e independe da cultura da máquina. Quando todos os critérios empatam, a ordenação estável preserva a ordem de entrada e as duplicatas.

**Matriz oficial.**

| Critérios | Saída |
|---|---|
| Título crescente | 3, 4, 1, 2 |
| Autor crescente; título decrescente | 1, 4, 3, 2 |
| Edição decrescente; autor decrescente; título crescente | 4, 1, 3, 2 |
| Entrada nula | `OrdenacaoException` |
| Entrada vazia | Coleção vazia |

Casos adicionais verificam o desempate do padrão, o autor decrescente entre livros com o mesmo ano, edição do JSON sem recompilação, entradas de configuração inválidas, estabilidade e preservação da coleção original. Os testes usam os arquivos de configuração reais e o mesmo contrato público que seria usado por um consumidor.
