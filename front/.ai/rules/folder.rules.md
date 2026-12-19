# Folder Rules

Estrutura **feature-first + Clean Architecture**. Cada feature é uma pasta autocontida com as 4 camadas de [architecture.rules.md](architecture.rules.md).

```
src/app/
└── product/
    ├── application/
    │   ├── use-cases/
    │   │   ├── create-product.use-case.ts
    │   │   ├── search-product.use-case.ts
    │   │   └── ...
    │   └── facade/
    │       └── product.facade.ts
    │
    ├── domain/
    │   ├── models/
    │   │   └── product.model.ts
    │   └── repositories/
    │       └── product.repository.ts        (interface)
    │
    ├── infrastructure/
    │   ├── repositories/
    │   │   └── http-product.repository.ts    (implementação)
    │   └── dtos/
    │       ├── create-product-request.dto.ts
    │       └── product-response.dto.ts
    │
    ├── presentation/
    │   ├── page/
    │   │   └── product-list.page.ts
    │   ├── components/
    │   │   └── product-card/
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
