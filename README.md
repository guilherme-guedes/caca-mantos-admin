# Admin - Caça Mantos

Projeto para gerenciamento das informações do website Caça Mantos (cacamantos.com.br).

!Projeto congelado (Migrado pra outro git provider por questões de infraestrutura e praticidade)!

Monorepo: [`backend/`](backend/README.md) (.NET 9) e [`frontend/`](frontend/README.md) (Angular 19).

## Setup

```sh
dotnet tool restore
dotnet husky install
```

- **pre-commit:** formatação + build do backend  
- **pre-push:** formatação, build, testes unitários e integração (WSL + Docker)

```sh
cd backend && dotnet format analyzers
```

Frontend: `cd frontend && npm install && npm start` — detalhes em [frontend/README.md](frontend/README.md).  
Backend: [backend/README.md](backend/README.md) · [API](backend/CacaMantos.Admin.API/README.md) · [Outbox](backend/CacaMantos.Admin.Outbox/README.md).
