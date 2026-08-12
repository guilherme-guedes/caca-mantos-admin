# CacaMantos.Admin.API

API REST do painel. Dev: `http://localhost:5030`. Métricas: `/metrics`.

É necessário configurar a connection string do Postgres.

```json
{
  "ConnectionStrings": {
    "BancoDados": "Server=HOST;Port=5432;Database=NOME;User Id=USER;Password=SENHA;Search Path=app,public;"
  }
}
```

Env equivalente: `ConnectionStrings__BancoDados`.

No Docker (`../Dockerfile`), informe a mesma variável no runtime (`ASPNETCORE_URLS` default `http://+:7005`).
