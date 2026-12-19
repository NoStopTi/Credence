# Front

Angular 22 (standalone, zoneless, Tailwind CSS v4, Signal Forms).

```powershell
npm ci
npm start                              # http://localhost:5371, API local em http://localhost:5240
npx ng test --watch=false
npx ng build
```

O ambiente da API é escolhido à mão, nunca inferido: `connection.useConnectionString('DEV')` em
`src/main.ts` e o proxy correspondente (`proxy.dev.conf.json`, `proxy.hom.conf.json` ou
`proxy.prod.conf.json`; `npm start -- --proxy-config proxy.hom.conf.json`). Ajuste os endereços de
HOM e PRO, que vêm como exemplo.

Identidade do sistema: `src/theme.css`, `public/branding/` e
`src/app/core/config/app-identity.constants.ts`. Convenções em [CLAUDE.md](CLAUDE.md) e `.ai/`.
