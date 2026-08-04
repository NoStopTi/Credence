# CSS Rules

Referência de encapsulamento/estilo de componente: [component-styling.md](../../.agents/skills/angular-developer/references/component-styling.md). Integração Tailwind (v4, via `@theme` em CSS — nunca `tailwind.config.js`): [tailwind-css.md](../../.agents/skills/angular-developer/references/tailwind-css.md). Tokens de cor/espaçamento/raio/sombra obrigatórios: [DESIGN_SYSTEM.md §3](../DESIGN_SYSTEM.md#3-tokens-de-design) e §8.

## Encapsulamento

✅ Sempre
- Estilo de componente vive no arquivo do próprio componente (`styles`/`styleUrl`), respeitando o encapsulamento padrão do Angular (`ViewEncapsulation.Emulated`).
- Estilos verdadeiramente globais (reset, tipografia base, tokens) ficam em um único arquivo global, pequeno e revisado.

❌ Nunca
- `::ng-deep` para "vazar" estilo de um componente para outro — se dois componentes precisam compartilhar estilo, extrair para uma classe utilitária global ou token, não perfurar o encapsulamento.
- `!important` como solução de especificidade — resolver a raiz da colisão de seletores.

## Metodologia e responsividade

✅ Sempre
- Mobile-first: media queries partem do menor breakpoint para o maior.
- Custom properties (`--cor-primaria`, `--espacamento-md`) como design tokens, nunca valores mágicos repetidos.
- Convenção BEM (ou equivalente) para classes CSS globais/utilitárias fora do escopo de um componente.

❌ Nunca
- Seletores baseados em estrutura profunda (`div > div > span:nth-child(3)`) — frágeis a qualquer mudança de template.
