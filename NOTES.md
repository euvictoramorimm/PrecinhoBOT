# Notas de ensino

- O aluno está acompanhando uma disciplina que avança rapidamente para API e arquitetura antes de consolidar os fundamentos de C#.
- Priorizar explicações em português, exemplos do PrecinhoBOT e exercícios pequenos com feedback imediato.
- Separar a trilha de entrega acadêmica da trilha de aprendizado, conectando as duas sempre que possível.
- Não registrar um conteúdo como aprendido apenas porque foi apresentado. Pedir evidência por explicação ou exercício concluído.

## Atributos em C# (`[...]`)

- Em 26/10/2026, Victor pediu para registrar o conceito que chamou de "decorator": entendeu que `[ApiController]`, `[HttpGet]` e `[Route]` ajudam a identificar para que serve o código.
- Ajuste do conceito: em C#, esses elementos se chamam **atributos**. São metadados aplicados a classes, métodos ou outros elementos; o ASP.NET Core lê esses metadados para definir comportamentos. Não descrevem o arquivo inteiro e não são apenas comentários.
- `[ApiController]` ativa comportamentos próprios de controllers de API, como respostas automáticas para erros de validação do modelo.
- `[Route("api/[controller]")]` define o padrão da rota. Em `ProdutosController`, `[controller]` é substituído por `Produtos`, formando `api/Produtos`.
- `[HttpGet]` indica que o método atende requisições HTTP GET. No método `ObterTodos`, combinado com a rota da classe, atende `GET /api/Produtos`.
- Entendimento inicial registrado; a aplicação do conceito ainda precisa ser verificada em uma explicação ou exercício.
