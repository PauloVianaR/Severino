# Severino

Master solution consolidando backend, admin web e mobile.

## Sobre

É um MVP mobile/web app que facilita o encontro entre prestadores de serviço e pessoas que precisam deles.
Para isso conta com 3 tipos de acesso, sendo eles:

### Cliente
- **Página inicial** no estilo ifood, com facilidade de busca por serviços, melhores avaliados, prestadores mais próximos entre outros
- **Busca inteligente** por serviço utilizando **geolocalização em tempo real** para buscar os melhores prestadores mais próximos
- **Página de consulta** de pedidos, agendados, pagamentos, chat com o prestador, entre outros
- Perfil configurável

### Prestador
- **Dashboard inicial** mostrando serviços totais, avaliação, novas solicitações e etc
- **Catálogo configurável** de serviços que presta, categorias, seu preço pelo trabalho
- **Página de consulta** de pedidos, agendados, chat com o cliente, entre outros
- Perfil configurável

### Admin
- Perfil de acesso no próprio **app** e também via **WEB**
- **Dashboard** de informações, receitas, gráficos, totalizadores e etc
- Controle de categorias
- Controle de serviços 
- Controle de usuários
- Controle de disputas, em casos de desacordo do prestador com o cliente
- Controle de **configurações** gerais do app

## Estrutura

- `backend/`: solution .NET 8 com API, Domain, Infrastructure, testes e referencia ao Admin Web
- `admin-web/`: projeto Blazor Web App com autenticação individual e estrutura inicial vazia
- `tests/Severino.AdminWeb.E2E/`: testes E2E do AdminWeb com Playwright + xUnit
- `mobile/`: app .NET MAUI com Shell base, estrutura por áreas incluindo Admin, e serviço de `SecureStorage`
- `database/`: schema MySQL inicial, seed de categorias e instruções de aplicação
- `docs/plan/`: documentos aprovados de arquitetura e roadmap

## Como rodar

### Visual Studio 2022 (recomendado)

Abra `Severino.sln` na raiz.

- Para iniciar múltiplos projetos ao mesmo tempo, clique com o botão direito na solução > **Configure Startup Projects...** > selecione **Multiple startup projects** e marque:
  - `Severino.Api` → Start
  - `Severino.AdminWeb` → Start
  - `Severino.Mobile` → Start
- O arquivo `Severino.slnLaunch.user` na raiz também contém uma configuração de múltiplos startups reconhecida pelo VS 2022 17.8+.

Portas padrão:
- **API**: `http://localhost:5000`
- **AdminWeb**: `http://localhost:5001`

### Script PowerShell (fallback)

Na raiz do repositório:

```powershell
.\start-all.ps1
```

Isso abre 3 janelas do PowerShell executando API, AdminWeb e Mobile (Android) simultaneamente.

### Manual (CLI)

```powershell
# API
cd .\backend\src\Severino.Api
dotnet run --urls "http://localhost:5000"

# Admin Web (outro terminal)
cd .\admin-web\Severino.AdminWeb
dotnet run --urls "http://localhost:5001"

# Mobile (outro terminal)
cd .\mobile\Severino.Mobile
dotnet build -t:Run -f net9.0-android
```

### Banco de dados

Consulte `database/README.md`.

## Build

```powershell
dotnet build Severino.sln
```

A master solution inclui API, Domain, Infrastructure, Tests, AdminWeb e MAUI.

## Testes E2E do AdminWeb

```powershell
$env:SEVERINO_ADMINWEB_BASE_URL = "http://localhost:5001"
dotnet test .\tests\Severino.AdminWeb.E2E\Severino.AdminWeb.E2E.csproj
```

## Decisão da solution

- `backend/Severino.sln` permanece intacto para compatibilidade com o fluxo original.
- `Severino.sln` na raiz é a solution consolidada para desenvolvimento integrado no VS 2022.
- O ecossistema administrativo é dual-admin: MAUI para mobilidade e Blazor Web para produtividade desktop, ambos consumindo a mesma API.