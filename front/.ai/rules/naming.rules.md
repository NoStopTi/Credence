# Naming Rules

| Tipo | Convenção | Exemplo |
|---|---|---|
| Componente | `XxxComponent` | `EmployeeCardComponent` |
| Página (rota) | `XxxPage` | `EmployeeListPage` |
| Facade | `XxxFacade` | `EmployeeFacade` |
| Use Case | `<Verbo><Entidade>UseCase` | `CreateEmployeeUseCase` |
| Repository (interface, Domain) | `XxxRepository` | `EmployeeRepository` |
| Repository (implementação, Infrastructure) | `<Origem>XxxRepository` | `HttpEmployeeRepository` |
| Model / Entity (Domain) | `Xxx` | `Employee` |
| DTO de request | `<Verbo><Entidade>Request` | `CreateEmployeeRequest` |
| DTO de response | `XxxResponse` | `EmployeeResponse` |
| Diretiva | `XxxDirective` | `HighlightDirective` |
| Pipe | `XxxPipe` | `CurrencyBrlPipe` |

## Regras gerais

- Arquivos em `kebab-case` seguindo o padrão Angular: `employee-card.component.ts`, `create-employee.use-case.ts`, `employee.repository.ts`.
- Classes/interfaces em `PascalCase`; variáveis e métodos em `camelCase`; constantes verdadeiramente globais em `SCREAMING_SNAKE_CASE`.
- Nome de arquivo reflete exatamente o nome da classe principal exportada.
- Booleanos com prefixo de pergunta: `isLoading`, `hasError`, `canSubmit`.
