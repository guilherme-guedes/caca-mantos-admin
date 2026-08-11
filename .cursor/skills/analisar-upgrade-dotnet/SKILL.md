---
name: analisar-upgrade-dotnet
description: >-
  Analisa upgrade de versão do .NET no backend (TFM, Directory.*.props,
  Dockerfiles, NuGet, SDK no WSL para Testcontainers) e só aplica alterações
  com confirmação explícita do usuário. Use quando pedir upgrade .NET,
  migrar netX, atualizar TargetFramework ou compatibilidade de pacotes.
---

# Analisar Upgrade .NET

Fluxo em **duas fases**. Por padrão só analisa e reporta. **Não altere arquivos** até o usuário confirmar explicitamente (ex.: "aplicar", "pode alterar", "faça o upgrade").

## Entrada

| Dado | Obrigatório | Exemplo |
|------|-------------|---------|
| TFM alvo | sim | `net10.0` |
| Escopo | não | `backend/` (padrão) |

Se o TFM alvo não vier na mensagem, pergunte antes de analisar.

## Fase 1 — Análise (somente leitura)

Levante a versão atual e o impacto do upgrade. Não edite nada.

### 1. TFM central e overrides

- Ler `backend/Directory.build.props` e `backend/Directory.Build.props` (ambos os nomes)
- Extrair `<TargetFramework>` / `<TargetFrameworks>`
- Buscar overrides em `**/*.csproj` (`TargetFramework`, `TargetFrameworks`)
- Anotar divergências entre projetos

### 2. Pacotes NuGet (central + csproj)

- Ler `backend/Directory.Packages.props` (`ManagePackageVersionsCentrally`)
- Listar `PackageVersion` ligados ao runtime/SDK (prefixos `Microsoft.AspNetCore.*`, `Microsoft.EntityFrameworkCore*`, `Microsoft.Extensions.*`, `Microsoft.NET.*`, `Npgsql.EntityFrameworkCore.*`, analyzers, test SDK)
- Em cada `.csproj`, listar `PackageReference` sem versão central (se houver)
- Para cada pacote Microsoft/EF/hosting alinhado ao TFM atual: indicar versão mínima compatível com o TFM alvo (nuget.org / docs oficiais)
- Marcar pacotes de terceiros que possam quebrar (FluentValidation, Serilog, Testcontainers, ArchUnit, etc.) como **verificar** ou **ok**

### 3. Dockerfiles

- Localizar `**/Dockerfile*` no repositório
- Checar tags `mcr.microsoft.com/dotnet/sdk:*` e `mcr.microsoft.com/dotnet/aspnet:*` (e runtime)
- Reportar se a major da imagem bate com o TFM alvo

### 4. SDK no WSL (Testcontainers / Docker)

Testcontainers e containers de teste costumam depender do ambiente Linux (WSL). Verificar e **alertar** se incompatível:

```powershell
wsl -- dotnet --list-sdks
wsl -- dotnet --version
```

Se `wsl` falhar ou não houver SDK com major do TFM alvo: incluir alerta bloqueante/recomendado no relatório (instalar SDK no WSL ou alinhar PATH).

Opcional no host Windows: `dotnet --list-sdks` — só para contexto; o alerta crítico é o WSL.

### 5. Outros pontos rápidos

- `global.json` (se existir): pin de SDK
- CI/workflows (`.github/workflows`, azure-pipelines, etc.): setup-dotnet / image tags
- README ou scripts que fixem `netX.0`

## Formato do relatório

```markdown
# Análise upgrade .NET → {TFM_ALVO}

## Resumo
- Atual: {TFM_ATUAL}
- Alvo: {TFM_ALVO}
- Pronto para aplicar: sim | não (motivos)

## Directory.*.props
| Arquivo | Situação | Ação sugerida |
|---------|----------|---------------|
| Directory.build.props | net9.0 | → net10.0 |
| Directory.Packages.props | N pacotes a alinhar | listar |

## Csproj (overrides)
| Projeto | TFM | Ação |
|---------|-----|------|

## NuGet
| Pacote | Atual | Sugerido | Risco |
|--------|-------|----------|-------|

## Docker
| Arquivo | Tag atual | Tag sugerida |
|---------|-----------|--------------|

## WSL / Testcontainers
- SDK WSL: {versão ou erro}
- Alerta: ...

## Plano de alteração (só após confirmação)
1. ...
2. ...
```

Ao final: perguntar se deve **aplicar** o plano. Sem confirmação explícita, parar.

## Fase 2 — Aplicação (só com confirmação explícita)

Após "aplicar" / "pode alterar" / equivalente:

1. Atualizar `TargetFramework` em `Directory.build.props` / `Directory.Build.props`
2. Remover ou alinhar overrides nos `.csproj` só se necessário
3. Atualizar versões em `Directory.Packages.props` conforme o plano (pacotes Microsoft/EF alinhados ao TFM; terceiros só se o plano listou versão)
4. Atualizar tags nos Dockerfiles
5. Se houver `global.json` / CI no plano, atualizar
6. **Não** instalar SDK no WSL automaticamente — só lembrar o comando/alerta se ainda incompatível
7. Rodar `dotnet restore` e `dotnet build` no `backend/` (e testes se o usuário pedir)
8. Reportar o que mudou e falhas restantes

## Regras

- Análise primeiro; alteração só com confirmação explícita nesta conversa
- Não instalar pacotes NuGet novos sem pedido
- Preferir mudança central (`Directory.*.props`) a editar dezenas de csproj
- Se um pacote não tiver versão clara compatível: marcar no relatório e **não** chutar versão na aplicação
- Manter nomenclatura e estilo do repositório; não criar README da migração
