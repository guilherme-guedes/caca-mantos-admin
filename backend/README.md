# Backend
API para o painel administrativo do Caça Mantos

## Negócio
- Retorno de consulta de time com homonimos preenchidos e pai <<
- Endpoint para listar times elegíveis para serem homônimos (não principais e não homônimos de outro);

## Geral
- Reestruturar (corrigir analyser e exceções editorconfig + noWarn (csproj) e directory.build)
- Migrar banco mongo dev para cloud (mesmo server prod ? ver outro usuario) <<

- middleware para log, cache e validação
- CI (Github actions)
- Configurar / atualizar start e deploy (projeto infra) considerando postgres e mongo
- Testes e2e
- Analise de codigo (cobertura, badsmells, qtd linhas classe, metodo, etc)
- Logs (estruturados)
- Metricas e observabilidade