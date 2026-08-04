# Folder Rules

Estrutura **feature-first + Clean Architecture**. Cada feature é uma pasta autocontida com as 4 camadas de [architecture.rules.md](architecture.rules.md).

```
src/app/
└── employee/
    ├── application/
    │   ├── use-cases/
    │   │   ├── create-employee.use-case.ts
    │   │   ├── search-employee.use-case.ts
    │   │   └── ...
    │   └── facade/
    │       └── employee.facade.ts
    │
    ├── domain/
    │   ├── models/
    │   │   └── employee.model.ts
    │   └── repositories/
    │       └── employee.repository.ts        (interface)
    │
    ├── infrastructure/
    │   ├── repositories/
    │   │   └── http-employee.repository.ts    (implementação)
    │   └── dtos/
    │       ├── create-employee-request.dto.ts
    │       └── employee-response.dto.ts
    │
    ├── presentation/
    │   ├── page/
    │   │   └── employee-list.page.ts
    │   ├── components/
    │   │   └── employee-card/
    │   ├── dialogs/
    │   ├── pipes/
    │   └── directives/
    │
    └── routes.ts
```

## Regras

✅ Sempre
- Nova funcionalidade cria/estende uma pasta de feature própria seguindo esse padrão.
- Código realmente compartilhado entre features (ex. um `DatePipe` customizado, um design system de componentes puros de UI) vive em uma pasta `shared/` — mas pequena e curada.

❌ Nunca
- `shared/services`, `shared/models`, `shared/utils` como "gaveta" genérica que cresce sem controle. Se um arquivo em `shared/` só é usado por uma feature, ele pertence à feature.
- Feature que mistura arquivos de camadas diferentes na mesma pasta sem a separação `application/domain/infrastructure/presentation`.

Ver [naming.rules.md](naming.rules.md) para a convenção de nomes de arquivo/classe e [templates/](../templates/) para o conteúdo esperado de cada arquivo.
