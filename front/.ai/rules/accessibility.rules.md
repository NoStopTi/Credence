# Accessibility Rules

Baseline: **WCAG 2.2 AA**. Para componentes headless acessíveis (Accordion, Listbox, Combobox, Menu, Tabs, Toolbar, Tree, Grid), usar Angular Aria — ver [angular-aria.md](../../.agents/skills/angular-developer/references/angular-aria.md). Especificação visual (contraste de tokens, área de toque) em [DESIGN_SYSTEM.md §5](../DESIGN_SYSTEM.md#5-acessibilidade-wcag-22-aa).

## Obrigatório em todo componente interativo

✅ Sempre
- Todo input de formulário tem `<label>` associado.
- Todo elemento clicável interativo é um `<button>`/`<a>` nativo, ou tem `role` + suporte a teclado equivalente se precisar ser outro elemento.
- Contraste de cor mínimo AA (4.5:1 para texto normal, 3:1 para texto grande) — validar tokens de cor em [css.rules.md](css.rules.md).
- Navegação e ativação por teclado (Tab, Enter/Space, Esc para fechar modais) funcionando sem mouse.
- `aria-label`/`aria-labelledby` em ícones/botões sem texto visível.
- Foco visível (`:focus-visible`) nunca removido sem substituto equivalente.
- Área clicável mínima de 44×44px em qualquer elemento interativo (botão, ícone clicável, item de menu).

❌ Nunca
- `tabindex` positivo (quebra a ordem natural de tabulação).
- Remover outline de foco (`outline: none`) sem fornecer um indicador visual alternativo.
- Informação transmitida só por cor (ex. erro só em vermelho, sem ícone/texto).

## Teste

Todo componente com interação de teclado/foco relevante deve ter teste cobrindo isso — ver [testing.rules.md](testing.rules.md).
