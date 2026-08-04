# Git Rules

## Commits

✅ Sempre — [Conventional Commits](https://www.conventionalcommits.org/):
```
feat(employee): adiciona busca por status
fix(auth): corrige refresh de token expirado
chore(deps): atualiza angular para v20
refactor(employee): extrai CreateEmployeeUseCase
test(employee): cobre EmployeeRepository
```

## Branches

- `feature/<escopo-curto>` — nova funcionalidade.
- `fix/<escopo-curto>` — correção de bug.
- `chore/<escopo-curto>` — manutenção, dependências, configuração.

## Pull Requests

✅ Sempre
- Escopo único por PR (uma feature, um fix) — PR pequeno é mais fácil de revisar e reverter.
- Lint e testes verdes antes de abrir/marcar como pronto para review.
- Descrição do PR explica o "porquê", não repete o diff.
- Rodar o checklist de [review.rules.md](review.rules.md) antes de pedir review humano.

❌ Nunca
- Merge direto na branch principal sem PR/review.
- `git push --force` em branch compartilhada sem combinar com o time.
- Squash de commits que apaga o histórico de decisão em PRs grandes/sensíveis — preferir rebase interativo local antes de abrir o PR.
