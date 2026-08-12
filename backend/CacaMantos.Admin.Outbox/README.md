# CacaMantos.Admin.Outbox

Worker com publicador (outbox → RabbitMQ) e consumidor de cache (fila → Redis). Precisa de Postgres, RabbitMQ e Redis configurados.

Exemplo de configuração (valores fictícios):

```json
{
  "Outbox": {
    "IntervaloSegundos": 5,
    "TamanhoLote": 50
  },
  "ConnectionStrings": {
    "BancoDados": "Server=HOST;Port=5432;Database=NOME;User Id=USER;Password=SENHA;Search Path=app,public;"
  },
  "RabbitMq": {
    "Publicador": {
      "Host": "localhost",
      "Port": 5672,
      "Usuario": "user-pub",
      "Senha": "SENHA",
      "VirtualHost": "/",
      "Exchange": "exemplo.events",
      "Dlx": "exemplo.dlx"
    },
    "Consumidor": {
      "Host": "localhost",
      "Port": 5672,
      "Usuario": "user-sub",
      "Senha": "SENHA",
      "VirtualHost": "/",
      "RetryExchange": "exemplo.retry",
      "MaxTentativas": 3,
      "Cache": {
        "Fila": "exemplo.cache",
        "RoutingKeyRetry": "exemplo.cache.retry"
      },
      "Scrapper": {
        "Fila": "exemplo.scrapper",
        "RoutingKeyRetry": "exemplo.scrapper.retry"
      },
      "Website": {
        "Fila": "exemplo.website",
        "RoutingKeyRetry": "exemplo.website.retry"
      }
    }
  },
  "Redis": {
    "ConnectionString": "127.0.0.1:6379"
  }
}
```

Env: `ConnectionStrings__BancoDados`, `Outbox__*`, `RabbitMq__Publicador__*`, `RabbitMq__Consumidor__*` / `Cache__*` / etc., `Redis__ConnectionString`.
