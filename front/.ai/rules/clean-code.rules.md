# Clean Code Rules

Limites objetivos e mensuráveis (baseados em Robert C. Martin). Se um limite precisar ser quebrado, é sinal de que a responsabilidade deve ser dividida — não de que o limite deve ser ignorado.

| Item | Limite |
|---|---|
| Função/método | ≤ 20 linhas |
| Níveis de `if`/loop aninhados | ≤ 2 |
| Classe (service, use case, repository) | ≤ 250 linhas |
| Componente (`.ts` do componente) | ≤ 300 linhas |
| Parâmetros por função | ≤ 3 |

## Regras adicionais

✅ Sempre
- Nomes revelam intenção (`calculateMonthlySalary`, não `calc` ou `doStuff`).
- Uma função faz uma coisa; se o nome tem "e" (`validateAndSave`), provavelmente são duas funções.
- Parâmetros booleanos posicionais viram objeto de opções: `save(user, { notify: true, silent: false })` em vez de `save(user, true, false, true)`.

❌ Nunca
- Comentários que explicam "o quê" o código faz — o código deve ser autoexplicativo. Comentários só para "por quê" não óbvio.
- Números/strings mágicos sem constante nomeada.
- Código morto ou comentado "para o caso de precisar depois".

Ver também [solid.rules.md](solid.rules.md) e [naming.rules.md](naming.rules.md).
