# PrecinhoBOT

API em C# para cadastrar produtos e lojas, acompanhar ofertas e preparar a
publicação de promoções em canais de notificação.

O projeto também é usado como trilha prática de aprendizado de C#. Por isso, o
repositório contém exercícios, aulas e registros de aprendizagem além do código
da aplicação.

## Estado atual

O MVP da API já possui:

- modelos de domínio para categorias, produtos, lojas, ofertas, histórico de
  preços, canais de notificação e promoções publicadas;
- controllers, serviços e repositórios para as sete entidades de domínio;
- operações CRUD e filtros de produtos por categoria e ofertas por produto;
- atualização específica do preço de uma oferta;
- documentação interativa com Swagger;
- armazenamento em memória seguro para acesso concorrente.

Os dados ainda são temporários: ficam em memória e são perdidos sempre que a
API é reiniciada. Banco de dados, coleta automática de ofertas e publicação em
canais reais ainda não foram implementados.

## Tecnologias

- C# e .NET 8 (LTS)
- ASP.NET Core Web API
- Swagger/OpenAPI
- arquitetura em camadas, atualmente dividida entre `Api` e `Business`

## Estrutura do repositório

```text
PrecinhoBOT.sln
├─ src/
│  ├─ PrecinhoBOT.Api/       # Controllers, serviços, repositórios e bootstrap
│  └─ PrecinhoBOT.Business/  # Entidades e regras centrais do domínio
├─ exercises/                # Exercícios práticos de C#
├─ lessons/                  # Aulas da trilha de aprendizado
├─ learning-records/         # Registros do conteúdo praticado
├─ assets/                   # Recursos usados pelas aulas
├─ MISSION.md                # Objetivo da trilha de aprendizado
├─ NOTES.md                  # Notas de acompanhamento
└─ RESOURCES.md              # Referências de estudo
```

Projetos planejados para as próximas etapas:

- `PrecinhoBOT.Data`: persistência com EF Core e PostgreSQL;
- `PrecinhoBOT.Sources`: integrações e coletores de ofertas;
- `PrecinhoBOT.Notifiers`: publicação em Telegram, Discord e outros canais.

## Pré-requisitos

Instale o SDK do .NET 8 e confirme a instalação:

```powershell
winget install --id Microsoft.DotNet.SDK.8 --source winget
dotnet --version
```

A versão exibida deve começar com `8.0`.

## Executando a API

Na raiz do repositório:

```powershell
dotnet restore
dotnet run --project src/PrecinhoBOT.Api
```

No ambiente de desenvolvimento, a documentação interativa fica disponível em:

- `http://localhost:5127/swagger`
- `https://localhost:7086/swagger`

Ao usar HTTPS localmente, o navegador pode pedir a confirmação do certificado
de desenvolvimento.

## Endpoints

| Recurso | Rota base | Operações disponíveis |
| --- | --- | --- |
| Categorias | `/api/categorias` | listar, buscar por ID, criar, atualizar e remover |
| Produtos | `/api/produtos` | CRUD e filtro `?categoriaId={guid}` |
| Lojas | `/api/lojas` | listar, buscar por ID, criar, atualizar e remover |
| Ofertas | `/api/ofertas` | CRUD e filtro `?produtoId={guid}` |
| Preço da oferta | `/api/ofertas/{id}/preco` | atualizar com `PATCH` |
| Canais de notificação | `/api/canaisnotificacao` | listar, buscar por ID, criar, atualizar e remover |
| Histórico de preços | `/api/historicos-preco` | CRUD dos registros de preço de cada oferta |
| Promoções publicadas | `/api/promocoes-publicadas` | CRUD dos registros de publicação por oferta e canal |

Os identificadores e a data de criação das entidades são gerados pela própria
aplicação. A relação informada ao criar um produto ou uma oferta precisa existir
previamente.

O histórico registra o preço inicial da oferta e suas atualizações. O
`PUT /api/historicos-preco/{id}` corrige o valor de um registro e preserva sua
data de captura. O CRUD de promoções publicadas mantém os registros de
publicação em memória. O envio para canais reais é uma etapa futura.

## Roteiro para a apresentação

Com a API aberta no Swagger, copie os IDs devolvidos pelos `POST` para usar nas
requisições seguintes.

1. **Categoria.** Envie `POST /api/categorias` com
   `{"nome":"Eletrônicos","slug":"eletronicos"}`. Consulte pelo ID com `GET` e
   edite com `PUT`, enviando no corpo o mesmo `id` da rota e o novo `nome` e
   `slug`. Mostre como o controller chama `CategoriaService.CriarAsync` e o
   serviço chama `AdicionarAsync` no repositório.
2. **Oferta e histórico.** Crie um produto em `/api/produtos` com `nome` e
   `categoriaId`. Crie uma loja em `/api/lojas` com `nome` e `urlBase`. Envie
   `POST /api/ofertas` com `produtoId`, `lojaId`, `urlProduto` e
   `precoAtual` de `100`. Envie `80` no corpo de
   `PATCH /api/ofertas/{id}/preco`. Consulte `GET /api/historicos-preco` e
   mostre as duas capturas da mesma oferta. Para mostrar o CRUD do histórico,
   faça um `POST` com `ofertaProdutoId` e `preco` de `79`, corrija esse registro
   com `PUT /api/historicos-preco/{id}` e `{"preco":78}`, depois exclua-o.
3. **Promoção publicada.** Crie um canal em `/api/canaisnotificacao` com
   `nome` e `identificadorExterno`. Envie `POST /api/promocoes-publicadas`
   com `ofertaProdutoId`, `canalNotificacaoId` e `precoNaPublicacao` de `80`.
   Consulte pelo ID, faça um `PUT` com os mesmos vínculos e o valor
   corrigido e finalize com `DELETE`. Repita o `GET` para mostrar o `404`.

## Compilação

Para restaurar as dependências e validar toda a solução:

```powershell
dotnet build PrecinhoBOT.sln
```

## Trilha de aprendizado

Os exercícios podem ser executados individualmente. Exemplo:

```powershell
dotnet run --project exercises/01-classes-objetos
```

Cada exercício com instruções próprias possui um `readme.md` em seu diretório.
O objetivo geral da trilha está descrito em [MISSION.md](MISSION.md), e as
referências recomendadas ficam em [RESOURCES.md](RESOURCES.md).

## Próximos passos

- adicionar testes automatizados;
- implementar persistência com EF Core e PostgreSQL;
- criar o histórico persistente de preços;
- integrar fontes reais de promoções;
- publicar promoções em canais de notificação.
