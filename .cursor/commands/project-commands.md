# project-commands

## Backend

@create-endpoint: Crie um novo endpoint (se já não houver) respeitando regras já estabelecidas e seguindo:
- Minimal API
- Vertical Slice
- Injeção de dependências
- classe para request/response
- Validação com FluentValidation

@create-entity: Crie uma entidade (se já não houver) respeitando regras já estabelecidas e seguindo:
- Propriedades e atributos privados
- Prefira imutabilidade mas utilize class 
- Verifique se há algum campo que deve usar o tipo de um VO já existente
- Use construtor primário se possível

## Frontend

@create-component: Crie um componente Angular standalone seguindo:
- inject() para dependências