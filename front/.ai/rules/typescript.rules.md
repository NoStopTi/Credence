# TypeScript Rules

## `tsconfig.json`

✅ Sempre ativar
- `"strict": true`
- `"strictNullChecks": true`
- `"noUncheckedIndexedAccess": true`
- `"exactOptionalPropertyTypes": true`

## Tipos

✅ Sempre
- `readonly` em propriedades de classes/interfaces que não mudam após construção.
- `const` por padrão; `let` só quando a variável realmente é reatribuída.
- `interface` para formatos de objeto/contratos (models, DTOs, repositórios); `type` para unions, tuplas e utilitários.
- `enum` apenas quando o conjunto de valores é fechado e usado em múltiplos lugares (ex. status de domínio). Prefira union de string literais (`type Status = 'ativo' | 'inativo'`) quando o enum for local a um único arquivo.

❌ Nunca
- `any`. Use `unknown` + type guard, ou tipe corretamente.
- `as` para forçar tipo sem um type guard/validação por trás (cast "de fé").
- Desabilitar regras de tipagem com comentários (`// @ts-ignore`) sem justificativa registrada em comentário na mesma linha.

## Nulidade

- Prefira optional chaining (`?.`) e nullish coalescing (`??`) a checagens manuais de `null`/`undefined`.
- Funções que podem não encontrar um resultado retornam `T | undefined`, nunca `null` misturado com `undefined` no mesmo domínio.
