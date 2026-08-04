# Architecture Rules

A regra mais importante deste projeto. Define as camadas e a direção permitida de dependência. Todo código gerado por IA ou humano deve respeitar isto antes de qualquer outra convenção.

## Camadas

```
Presentation
    ↓
Application
    ↓
Domain
    ↑
Infrastructure
```

- **Presentation**: Pages, Components, Directives, Pipes. Só conhece Application (via Facade). Nunca chama `HttpClient`, repositórios ou storage diretamente.
- **Application**: Use Cases, Facades. Orquestra regras de domínio e repositórios. É a única camada que Presentation pode importar.
- **Domain**: Entities, interfaces de repositório (`XxxRepository` como `interface`, não implementação), regras de negócio puras. **Nunca importa nada de `@angular/*`, `rxjs`, `HttpClient` ou storage.** É TypeScript puro, testável sem TestBed.
- **Infrastructure**: Repositories (implementação concreta das interfaces do Domain), clientes HTTP, storage, DTOs e mapeadores DTO ↔ Model.

## Regra de dependência

✅ Sempre
- Presentation → Application → Domain.
- Infrastructure → Domain (implementa as interfaces definidas no Domain).
- Injeção de dependência resolve a interface do Domain para a implementação de Infrastructure via `providers` (ver [defining-providers.md](../../.agents/skills/angular-developer/references/defining-providers.md)).

❌ Nunca
- `Component → HttpClient` direto.
- `Component → Repository` direto (sempre passa por Facade/Use Case).
- Domain importando qualquer símbolo de Angular, RxJS ou `fetch`/`localStorage`.
- Application ou Domain conhecendo detalhes de UI (nada de `Router`, `MatDialog`, etc. dentro de Use Cases).

## Exemplo de fluxo

`EmployeeListPage` → `EmployeeFacade` → `SearchEmployeesUseCase` → `EmployeeRepository` (interface, Domain) → `HttpEmployeeRepository` (implementação, Infrastructure).

Veja [folder.rules.md](folder.rules.md) para onde cada arquivo vive no disco e [templates/](../templates/) para esqueletos prontos de cada camada.
