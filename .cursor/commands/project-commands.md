# project-commands

## Backend

@create-endpoint: Crie um novo endpoint (se já não houver) respeitando regras já estabelecidas e seguindo:
- Fast endpoints em minimal API
- Injeção de dependências
- Service com lógica
- DTO para request/response
- Validação com FluentValidation

@create-repo: Crie um repositorio (se já não houver) respeitando regras já estabelecidas e seguindo:
- Injeção de dependências
- Implementar interface "I[NomeRepositorio]"
- DTO para classe de dados (com sufixo "Documento" quando for banco de documentos [mongodb] ou "DB" em ORMs/Relacional)

@create-entity: Crie uma entidade (se já não houver) respeitando regras já estabelecidas e seguindo:
- Propriedades e atributos privados
- Prefira imutabilidade mas utilize class 
- Verifique se há algum cmapo que deve usar o tipo de um VO já existente
- Use construtor primário

## Frontend

@create-component: Crie um componente Angular standalone seguindo:
- inject() para dependências