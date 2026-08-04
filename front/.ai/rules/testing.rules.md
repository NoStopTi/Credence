# Testing Rules

Referências de API/ferramentas: [testing-fundamentals.md](../../.agents/skills/angular-developer/references/testing-fundamentals.md) (Vitest, TestBed), [component-harnesses.md](../../.agents/skills/angular-developer/references/component-harnesses.md), [router-testing.md](../../.agents/skills/angular-developer/references/router-testing.md), [e2e-testing.md](../../.agents/skills/angular-developer/references/e2e-testing.md) (Cypress).

## Cobertura obrigatória por camada

| Camada | Cobertura |
|---|---|
| Use Case (Application) | 100% |
| Repository (Infrastructure) | 100% |
| Facade (Application) | 100% |
| Componente (Presentation) | Cobrir apenas a lógica (inputs → outputs, estado derivado), não o HTML/markup |
| E2E (Cypress) | Fluxos críticos de negócio, não cada tela |

## Regras

✅ Sempre
- Domain e Use Cases são testáveis sem `TestBed` (TypeScript puro) — se precisar de `TestBed` para testar um Use Case, é sinal de que ele está acoplado a Angular e viola [architecture.rules.md](architecture.rules.md).
- Repository testado com HTTP mockado (`HttpTestingController` ou equivalente), nunca contra API real.
- Componentes testados via Harness (ver referência acima) em vez de `fixture.nativeElement.querySelector` frágil.

❌ Nunca
- Teste que só existe para "bater a métrica de cobertura" sem validar comportamento real.
- Mock do Domain/regra de negócio dentro de teste de componente — o componente deve mockar a Facade, não a regra de negócio.
