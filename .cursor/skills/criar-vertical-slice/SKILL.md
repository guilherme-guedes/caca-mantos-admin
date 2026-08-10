---
name: criar-vertical-slice
description: >-
  Cria a estrutura básica de um módulo vertical slice (Endpoint, Handler,
  RouteConsts, Request, Response)no padrão.
  Use quando o usuário pedir para criar módulo, feature, use case, endpoint
  ou vertical slice em API .NET do repositório.
---

# Criar Vertical Slice

Gera **apenas** a estrutura básica de um use case. Não implementa regra de negócio.

## Entrada obrigatória

| Dado | Obrigatório | Exemplo |
|------|-------------|---------|
| Módulo | sim | `Times` |
| Use case | sim | `ObterTime` |
| Projeto API alvo | se ambíguo | `backend` |

Se o usuário informar só o módulo, **pergunte o nome do caso de uso** antes de gerar.

## Path base das features

No projeto alvo, localize nesta ordem (use a primeira que existir):

1. `Aplicacao/Features`
2. `Features`

Se nenhuma existir, crie `Features`.

Pasta final: `{pathBase}/{Modulo}/{UseCase}/`

Se a pasta do módulo não existir, crie. Se `RouteConsts.cs` já existir no módulo (`{pathBase}/{Modulo}/RouteConsts.cs`), **não** sobrescreva.

## Arquivos gerados

Copie os templates de `templates/`, substituindo placeholders:

| Placeholder | Valor |
|-------------|-------|
| `{{NAMESPACE}}` | `CacaMantos.Admin.API.Features.{{MODULO}}.{{USE_CASE}}` |
| `{{MODULO}}` | nome do módulo PascalCase plural (ex: `Times`, `Lojas`) |
| `{{USE_CASE}}` | nome do use case PascalCase |
| `{{ROTA}}` | rota kebab-case do módulo (ex: `times`) |
| `{{USINGS}}` | usings necessários (`IApiEndpoint`, `Features.{{MODULO}}` para RouteConsts, `ContextoBanco`) |

| Arquivo | Template | Destino | Quando |
|---------|----------|---------|--------|
| `RouteConsts.cs` | `RouteConsts.cs.tpl` | `{Modulo}/` | só se o módulo for novo |
| `{{USE_CASE}}.Endpoint.cs` | `Endpoint.cs.tpl` | `{Modulo}/{UseCase}/` | sempre |
| `{{USE_CASE}}.Handler.cs` | `Handler.cs.tpl` | `{Modulo}/{UseCase}/` | sempre |
| `{{USE_CASE}}.Request.cs` | `Request.cs.tpl` | `{Modulo}/{UseCase}/` | sempre |
| `{{USE_CASE}}.Response.cs` | `Response.cs.tpl` | `{Modulo}/{UseCase}/` | sempre |

## Regras

- Código em português; `internal sealed` nas implementações; `record` em Request/Response
- Endpoint implementa `IApiEndpoint` do projeto
- Handler com `ExecutarAsync` e primary constructor recebendo `ContextoBanco` (stub pode lançar `NotImplementedException`)
- Não gere Validator, Mapping, README, testes, repositórios ou DI — só os tipos acima
- Após criar, lembre o usuário de registrar o Handler como `Scoped` no DI do projeto, se aplicável
- Endpoints já registrados via `RegisterApiEndpointsFromAssemblyContaining` não precisam de registro manual
- Persistência no handler via `ContextoBanco`; não criar repositório

## Exemplo

Entrada: módulo `Times`, use case `ObterTime`  
Saída:

```
Features/Times/RouteConsts.cs          (se módulo novo)
Features/Times/ObterTime/
  ObterTime.Endpoint.cs
  ObterTime.Handler.cs
  ObterTime.Request.cs
  ObterTime.Response.cs
```
