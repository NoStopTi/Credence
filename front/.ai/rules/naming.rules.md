# Naming Rules

| Tipo | Convenção | Exemplo |
|---|---|---|
| Componente | `XxxComponent` | `ProductCardComponent` |
| Página (rota) | `XxxPage` | `ProductListPage` |
| Facade | `XxxFacade` | `ProductFacade` |
| Use Case | `<Verbo><Entidade>UseCase` | `CreateProductUseCase` |
| Repository (interface, Domain) | `XxxRepository` | `ProductRepository` |
| Repository (implementação, Infrastructure) | `<Origem>XxxRepository` | `HttpProductRepository` |
| Model / Entity (Domain) | `Xxx` | `Product` |
| DTO de request | `<Verbo><Entidade>Request` | `CreateProductRequest` |
| DTO de response | `XxxResponse` | `ProductResponse` |
| Diretiva | `XxxDirective` | `HighlightDirective` |
| Pipe | `XxxPipe` | `CurrencyBrlPipe` |

## Regras gerais

- Arquivos em `kebab-case` seguindo o padrão Angular: `product-card.component.ts`, `create-product.use-case.ts`, `product.repository.ts`.
- Classes/interfaces em `PascalCase`; variáveis e métodos em `camelCase`; constantes verdadeiramente globais em `SCREAMING_SNAKE_CASE`.
- Nome de arquivo reflete exatamente o nome da classe principal exportada.
- Booleanos com prefixo de pergunta: `isLoading`, `hasError`, `canSubmit`.
