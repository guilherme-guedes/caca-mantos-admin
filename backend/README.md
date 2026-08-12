# Backend

Solução `backend.sln` (.NET 9): API, Core, Outbox e testes.

| Projeto | Papel |
|---------|--------|
| `CacaMantos.Admin.API` | REST do painel |
| `CacaMantos.Admin.Core` | Domínio + EF |
| `CacaMantos.Admin.Outbox` | Publicador outbox + consumidor cache |
| `*Tests` | Unit / arch / integration |

Config: [API](CacaMantos.Admin.API/README.md) · [Outbox](CacaMantos.Admin.Outbox/README.md).

## Rodar

```sh
cd backend
dotnet restore
dotnet run --project CacaMantos.Admin.API
dotnet run --project CacaMantos.Admin.Outbox
```

API em dev: `http://localhost:5030`. Docker da API: porta `7005` (`ASPNETCORE_URLS`). Conexões e secrets via configuração do ambiente.

## Testes

```sh
dotnet test ./CacaMantos.Admin.API.UnitTests
dotnet test ./CacaMantos.Admin.Outbox.UnitTests
dotnet test ./CacaMantos.Admin.API.IntegrationTests
```

Integração usa Testcontainers (Docker). No push, roda via WSL.
