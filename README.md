# PrecinhoBOT

Bot que monitora promoções de computadores, peças de PC, jogos, celulares e
acessórios, e publica os achados em canais como Telegram/Discord.

Stack: C# / .NET 8 (LTS), arquitetura em camadas (`Api` / `Business` /
`Data`, inspirada no padrão DevIO), EF Core + PostgreSQL.

## Setup do ambiente (pra rodar o projeto do zero)

### 1. Instalar o .NET 8 SDK

O SDK é o que traz o compilador C# (Roslyn), o CLI (`dotnet new`,
`dotnet build`, `dotnet run`...) e as ferramentas de projeto. Sem ele, só dá
pra *rodar* apps .NET já prontos, não *criar/compilar*.

```powershell
winget install --id Microsoft.DotNet.SDK.8 --source winget
```

Fecha e abre um terminal novo, depois confirma:

```powershell
dotnet --version
# esperado: 8.0.x
```

Usamos a versão 8 porque é **LTS** (Long Term Support) — suporte estendido
da Microsoft, versão que a maioria das empresas roda em produção.

### 2. Editor: VS Code + C# Dev Kit

```powershell
code --install-extension ms-dotnettools.csdevkit
```

Dá IntelliSense, refactors e integração com o `dotnet` CLI direto no editor
(usa o mesmo motor Roslyn por baixo dos panos).

### 3. Clonar o repositório

```powershell
git clone https://github.com/euvictoramorimm/PrecinhoBOT.git
cd PrecinhoBOT
```

### 4. Rodar a API

```powershell
cd src/PrecinhoBOT.Api
dotnet run
```

O terminal vai mostrar uma URL tipo `https://localhost:XXXXX`. Abre no
navegador `https://localhost:XXXXX/swagger` (aceita o aviso de certificado
autoassinado, é normal em ambiente local) pra ver a documentação
interativa da API e testar os endpoints.

## Comandos usados na criação do projeto (referência)

Só documentando como o esqueleto atual foi gerado — não precisa rodar de
novo, é histórico:

```powershell
# Criar a solution (arquivo que agrupa os projetos)
dotnet new sln -n PrecinhoBOT

# Criar o projeto de Web API dentro de src/
dotnet new webapi -n PrecinhoBOT.Api -o src/PrecinhoBOT.Api

# Registrar o projeto na solution
dotnet sln add src/PrecinhoBOT.Api

# Gerar o .gitignore padrão pra projetos .NET (ignora bin/, obj/ etc)
dotnet new gitignore

# Commitar e enviar pro GitHub
git add .
git commit -m "Cria esqueleto inicial do projeto (PrecinhoBOT.Api)"
git push
```

## Estrutura do projeto (planejada)

```
PrecinhoBOT.sln
└─ src/
   ├─ PrecinhoBOT.Api          # Web API + worker de background (ponto de entrada)
   ├─ PrecinhoBOT.Business     # Regras de negócio, models de domínio, interfaces
   ├─ PrecinhoBOT.Data         # EF Core (contexto, mappings, migrations, repositórios)
   ├─ PrecinhoBOT.Sources      # Fontes de promoção plugáveis (scrapers/APIs por loja)
   └─ PrecinhoBOT.Notifiers    # Publicadores plugáveis (Telegram, Discord, ...)
```

Ainda em construção — só `PrecinhoBOT.Api` existe até agora, com o
endpoint de exemplo gerado pelo template (`/weatherforecast`).
