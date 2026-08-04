# Security Rules

## Input e output

✅ Sempre
- Validar todo input de formulário e todo boundary de API (nunca confiar que o backend valida sozinho).
- Deixar o Angular sanitizar HTML/URLs por padrão (interpolação `{{ }}` e bindings de propriedade).

❌ Nunca
- `bypassSecurityTrustHtml`/`bypassSecurityTrustUrl`/`DomSanitizer` por conveniência. Só quando há uma razão documentada (ex. renderizar HTML de fonte confiável e sanitizada no backend) e revisão explícita no PR.
- `innerHTML` com conteúdo vindo de input do usuário sem sanitização.

## Autenticação e dados sensíveis

✅ Sempre
- Token de autenticação anexado via `HttpInterceptor` central, nunca espalhado manualmente em cada chamada.
- Refresh/expiração de sessão tratado em um único lugar (interceptor + guard de rota).

❌ Nunca
- Guardar token de sessão/dado sensível em `localStorage` sem avaliação explícita do risco de XSS (preferir cookie `HttpOnly` quando o backend suportar).
- Secrets, chaves de API ou `.env` reais commitados no repositório — usar `environment.ts` para valores públicos e variáveis de ambiente/CI para segredos.
- Logar dados sensíveis (senha, token, CPF completo) no console ou em serviços de log.

## Dependências

- Rodar auditoria de dependências (`npm audit` ou equivalente) como parte do CI antes de merge.
