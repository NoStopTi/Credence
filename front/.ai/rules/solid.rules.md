# SOLID Rules

Aplicação prática dos 5 princípios no contexto Angular/Clean Architecture deste projeto.

## S — Single Responsibility

Cada classe (service, use case, facade, repository) tem um único motivo para mudar.

❌ Nunca
```ts
class EmployeeService {
  create() {}
  update() {}
  delete() {}
  search() {}
  exportToPdf() {}
  sendWelcomeEmail() {}
} // 500 linhas, 6 motivos para mudar
```

✅ Sempre — dividir em use cases de responsabilidade única:
`CreateEmployeeUseCase`, `UpdateEmployeeUseCase`, `DeleteEmployeeUseCase`, `SearchEmployeeUseCase`. Ver [templates/service.md](../templates/service.md).

## O — Open/Closed

Novo comportamento é adicionado via nova implementação de uma interface (ex. nova estratégia de desconto), não editando `if/else`/`switch` em código existente e testado.

## L — Liskov Substitution

Qualquer implementação de uma interface do Domain (ex. `EmployeeRepository`) deve ser substituível por outra (ex. `HttpEmployeeRepository` por `FakeEmployeeRepository` em teste) sem quebrar o comportamento esperado pelo consumidor.

## I — Interface Segregation

Interfaces de repositório/serviço pequenas e coesas. Não force um consumidor a depender de métodos que não usa (evitar uma `EmployeeRepository` "canivete suíço" com 20 métodos quando o Use Case só precisa de 2).

## D — Dependency Inversion

Application e Presentation dependem de abstrações do Domain (interfaces), nunca de classes concretas de Infrastructure. A implementação concreta é resolvida via injeção de dependência (`providers`), nunca instanciada com `new` dentro de um Use Case ou Facade.

Ver [architecture.rules.md](architecture.rules.md) para a regra de camadas por trás disso.
