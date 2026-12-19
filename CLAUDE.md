# Convenções de código — C# e Angular

Estas regras se aplicam sempre que código C# (`back/`) ou Angular (`front/`) for gerado, editado ou revisado neste repositório.

## 1. Idioma

- Código sempre em inglês: classes, métodos, variáveis, propriedades, comentários e nomes de arquivo.
- Português só em texto exibido ao usuário final (labels de UI, mensagens de validação/erro mostradas na tela) e na documentação de `docs/`.

## 2. Um arquivo `*Constants` por classe — fonte única de verdade por propriedade

Nenhuma classe (C#) ou model/feature (Angular) deve ter valor estático solto inline: comprimento máximo de string, precisão/escala decimal, nome de coluna/tabela, nome de rota, mensagem de erro, valor default, chave de configuração, claim name, etc.

- Toda classe que possui esse tipo de valor tem um arquivo de constantes dedicado, nomeado `<Entity>Constants` (C#) ou `<feature>.constants.ts` (Angular) — ex.: para uma entidade `Order`, o arquivo é `OrderConstants`; para uma feature Angular `orders`, o arquivo é `orders.constants.ts`.
- **Cada informação estática de uma propriedade é definida uma única vez**, no arquivo de constantes da classe dona daquela propriedade. Qualquer outro lugar do sistema que precise da mesma informação — validação de domínio, configuração do EF Core, validador do FluentValidation, DTO/Request, endpoint, formulário Angular, template HTML — **reutiliza essa mesma constante por referência**. Nunca redeclare o valor literal de novo em outro lugar.

Exemplo do padrão esperado (`<Entity>Configuration.cs`, configuração EF Core de uma entidade `<Entity>` com um campo `<Field>`):

```csharp
builder.Property(entity => entity.<Field>)
    .HasMaxLength(<Entity>Constants.Max<Field>Length)
    .IsRequired();
```

`<Entity>Constants.Max<Field>Length` é a única fonte de verdade para o tamanho máximo de `<Field>`. Se amanhã um validador do FluentValidation, um `<input maxlength>` no Angular, ou qualquer outro trecho precisar desse mesmo limite, ele importa/referencia essa constante — nunca repete o número literal solto em outro arquivo. Mudar o valor em um único lugar deve propagar o efeito para todo o sistema.

**Camada dona do valor**: quando o mesmo dado precisar existir em mais de uma camada (ex.: limite de tamanho usado tanto na validação de domínio quanto na coluna do banco), a camada mais interna é a dona canônica:

```
Domain (dono) → Application → Infrastructure → Api
```

As camadas externas referenciam a constante do Domain em vez de declarar a sua própria cópia do mesmo valor. Duas constantes diferentes guardando o mesmo dado (ex.: um `Max<Field>Length` no Domain e um `<Field>ColumnMaxLength` na Infrastructure, ambos com o mesmo valor) é uma violação desta regra e deve ser unificada — mantenha uma única constante e referencie-a de onde for preciso, mesmo entre projetos/camadas diferentes.

## 3. Organização física (C#): pasta `*Consts` dentro de cada pasta

Nenhuma pasta do backend deve ter arquivos `*Constants.cs` soltos misturados com as demais classes. Toda pasta que contém um ou mais `*Constants.cs` tem uma subpasta dedicada para eles:

- Nome da subpasta: singular do nome principal da pasta + sufixo `Consts` (ex.: pasta `Orders` → subpasta `OrderConsts`; pasta `Users` → `UserConsts`; pasta `Invoices` → `InvoiceConsts`). Se a pasta já é singular/atômica (ex.: `Stock`, `Security`, `Authorization`, `Middleware`, `Configuration`, `Seed`, `Persistence`), apenas acrescente `Consts` ao nome como está.
- **Todos** os `*Constants.cs` daquela pasta entram na mesma subpasta, mesmo que sejam de classes diferentes (ex.: `Domain/Orders/OrderConsts/` reúne `OrderConstants.cs`, `OrderItemConstants.cs` e `OrderStatusConstants.cs`).
- A subpasta física implica mudança de namespace, seguindo a convenção já usada no projeto (namespace = caminho de pastas): `<ProjectNamespace>.Domain.Orders` → `<ProjectNamespace>.Domain.Orders.OrderConsts`.
- Ao criar/mover um arquivo de constantes, ajuste também quem o consome: como C# não enxerga automaticamente um namespace filho a partir do namespace pai (só o contrário — um namespace filho enxerga o pai sem `using`), toda classe que referenciava a constante por estar no mesmo namespace, ou por estar em um namespace descendente do namespace onde a constante vivia antes, precisa ganhar um `using` explícito para o novo namespace (`using <ProjectNamespace>.Domain.Orders.OrderConsts;`).

Padrão a seguir: `back/<ProjectNamespace>.Domain/<Folder>/<Entity>Consts/<Entity>Constants.cs`, `back/<ProjectNamespace>.Api/Endpoints/<Folder>/<Entity>Consts/<Entity>EndpointConstants.cs`.

## 4. C#: `if` de uma linha sem chaves

Todo `if` cujo corpo seja uma única instrução deve ser escrito **sem** `{}` — a instrução vai direto na linha de baixo, indentada:

```csharp
if (string.IsNullOrWhiteSpace(code))
    throw new DomainException(<Entity>Constants.CodeRequiredMessage);
```

Nunca assim:

```csharp
if (string.IsNullOrWhiteSpace(code))
{
    throw new DomainException(<Entity>Constants.CodeRequiredMessage);
}
```

- Vale para qualquer `if`/`else if` cujo corpo caiba em uma única instrução (sem chaves), incluindo quando há um `else` — cada ramo é avaliado independentemente: se o `if` tem só uma linha, ele fica sem chaves mesmo que o `else` correspondente tenha várias (e vice-versa).
- Assim que o corpo precisar de mais de uma instrução, volta a usar `{}` normalmente.

## 5. Domain (C#): todo campo é um Value Object, nunca um tipo primitivo solto

Nenhuma entidade do Domain deve expor uma propriedade de tipo primitivo (`string`, `int`, `decimal`, etc. usados diretamente) quando esse campo tem alguma regra de negócio (obrigatoriedade, tamanho, formato, faixa de valor). Esse campo vira um Value Object dedicado, dono de toda a validação.

Exemplo do padrão esperado — antes (entidade genérica `<Entity>` com um campo `<Field>`):

```csharp
public class <Entity> : Entity
{
    public string <Field> { get; private set; } = string.Empty;

    public static <Entity> Create(string <field>)
    {
        Validate<Field>(<field>);
        return new <Entity> { <Field> = <field>.Trim() };
    }

    private static void Validate<Field>(string <field>)
    {
        if (string.IsNullOrWhiteSpace(<field>))
            throw new DomainException(<Entity>Constants.<Field>RequiredMessage);

        if (<field>.Trim().Length > <Entity>Constants.Max<Field>Length)
            throw new DomainException(string.Format(<Entity>Constants.<Field>TooLongMessage, <Entity>Constants.Max<Field>Length));
    }
}
```

Depois — o V.O. (`<Entity><Field>.cs`, ao lado da entidade, **fora** da subpasta `*Consts` da regra 3) concentra toda a validação, e a entidade só orquestra:

```csharp
public sealed class <Entity><Field> : IEquatable<<Entity><Field>>
{
    public string Value { get; }

    private <Entity><Field>(string value) => Value = value;

    public static <Entity><Field> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException(<Entity>Constants.<Field>RequiredMessage);

        var trimmed = value.Trim();

        if (trimmed.Length > <Entity>Constants.Max<Field>Length)
            throw new DomainException(string.Format(<Entity>Constants.<Field>TooLongMessage, <Entity>Constants.Max<Field>Length));

        return new <Entity><Field>(trimmed);
    }

    public override string ToString() => Value;
    public bool Equals(<Entity><Field>? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => Equals(obj as <Entity><Field>);
    public override int GetHashCode() => Value.GetHashCode();
}

public class <Entity> : Entity
{
    public <Entity><Field> <Field> { get; private set; } = null!;

    public static <Entity> Create(string <field>) => new() { <Field> = <Entity><Field>.Create(<field>) };
    public void Update<Field>(string <field>) => <Field> = <Entity><Field>.Create(<field>);
}
```

- **Nome do V.O.**: nome do campo, com o prefixo da entidade quando o mesmo nome de campo já existe em outra entidade do mesmo namespace (evita colisão) — ex.: `OrderStatus` em vez de um `Status` genérico compartilhado com `Invoice`, já que cada entidade tem sua própria regra de valores válidos. Quando o campo já é único no domínio, o V.O. pode ficar só com o nome do campo.
- **Onde mora**: nunca dentro da subpasta `*Consts` — lá só ficam classes `*Constants` (regra 3). Depende de quantas entidades donas de Value Objects o contexto reúne:
  - **Contexto com uma única entidade dona de Value Objects** (caso mais comum): o V.O. fica solto na mesma pasta do arquivo da entidade (ex.: `Domain/<Context>/<Entity><Field>.cs`), lado a lado com ela.
  - **Contexto com mais de uma entidade, cada uma dona dos seus próprios Value Objects** (ex.: um agregado com entidades filhas, cada uma isolada em sua subpasta): cada entidade ganha sua própria subpasta física dentro do contexto (`Domain/<Context>/<Entity>/`), com a classe da entidade na raiz dessa subpasta e uma subpasta `ValueObjects/` dedicada só aos V.O.s dela — nunca uma pasta `ValueObjects/` única compartilhada por mais de uma entidade, e nunca um V.O. solto ao lado do arquivo da entidade dentro dessa subpasta. O objetivo é manter os V.O.s sempre separados fisicamente (a) da classe da entidade dona e (b) dos V.O.s de qualquer outra entidade do mesmo contexto. A subpasta implica namespace filho, seguindo a mesma convenção de namespace-por-pasta da regra 3: `<ProjectNamespace>.Domain.<Context>.<Entity>` para a entidade, `<ProjectNamespace>.Domain.<Context>.<Entity>.ValueObjects` para os V.O.s dela.
  - Quando um contexto de entidade única ganha uma segunda entidade dona de Value Objects (ex.: um agregado que passa a ter entidades filhas com campos próprios, do jeito que um `Order` passa a ter `Items` e `Payments`), migre a estrutura para o padrão de múltiplas entidades acima antes de adicionar os novos V.O.s — não deixe V.O.s de entidades diferentes soltos na mesma pasta de contexto.
- **Forma da classe** (mesmo padrão em toda a codebase, sem exceção): `sealed class` implementando `IEquatable<T>`, construtor privado, `static Create(...)` fazendo toda validação e lançando `DomainException` com mensagens do `*Constants` da entidade, propriedade `Value` pública, `override ToString()`, `Equals`/`GetHashCode` por valor. Sem operador de conversão implícita — leitura fora do V.O. é sempre explícita via `.Value` (ou `.ToString()` quando o consumidor só precisa do texto).
- **Fronteira**: Commands, Requests, Results e DTOs da Application/Api continuam com tipos primitivos (`string`, `decimal`...) — são o limite externo do sistema. O V.O. só existe dentro do Domain; `Entity.Create(string raw)`/`Update(string raw)` recebem o primitivo e convertem internamente (`<Entity><Field>.Create(raw)`), e quem lê o campo para montar um DTO usa `.Value` explicitamente.
- **Infra (EF Core)**: mapeie com `HasConversion(vo => vo.Value, raw => Vo.Create(raw))`, mantendo `HasMaxLength`/`HasPrecision`/nome de coluna exatamente como estavam antes — a introdução do V.O. nunca deve gerar migration (mesmo tipo/tamanho de coluna, mesmo nome de campo salvo no banco). Se `dotnet ef migrations add` gerar uma migration vazia, é o esperado — descarte-a.

## 6. Angular: constantes por feature

- Cada feature mantém seu próprio `*.constants.ts` (ex.: `<feature>.constants.ts`) com todo texto de UI, rota, chave de storage e valor estático usado pelos componentes daquela feature.
- Quando um valor espelha uma constante do backend (ex.: um enum, um `maxlength`), o `.constants.ts` deve comentar a origem (`// Mirrors back/.../<Entity>Constants.cs — keep both in sync`) e os componentes da feature importam dali — nunca repetem o número/string direto no `.ts` ou no `.html`.

## 7. Ambientes: Docker + execução local (dev) e seleção manual de connection string

Todo sistema com front (`front/`) e back (`back/`) gerado neste repositório deve ser preparado para rodar em Docker usando variáveis de ambiente via `docker-compose` (`docker-compose.yml` + `.env` na raiz do sistema) — como já é feito atualmente. Além do Docker, o ambiente de desenvolvimento deve funcionar também quando o backend for executado diretamente com `dotnet watch run`, fora de container.

### 7.1 Três variáveis de ambiente por sistema — DEV / HOM / PRO

Todo sistema criado define exatamente 3 variáveis de ambiente, uma por ambiente, nomeadas com o nome do app em maiúsculas + sufixo do ambiente:

- `<NOME-DO-APP>-DEV` — connection string do banco local de desenvolvimento.
- `<NOME-DO-APP>-HOM` — connection string do banco de homologação.
- `<NOME-DO-APP>-PRO` — connection string do banco de produção.

Ex.: para um sistema `orders-api`, as variáveis são `ORDERS-API-DEV`, `ORDERS-API-HOM`, `ORDERS-API-PRO`.

- As 3 variáveis ficam declaradas no `docker-compose.yml` (ou no `.env` referenciado por ele) do sistema, para uso em container.
- Para rodar o backend fora do Docker com `dotnet watch run`, a variável `<NOME-DO-APP>-DEV` também deve existir como variável de ambiente da máquina de desenvolvimento (ou em `back/<Project>.Api/appsettings.Development.json`/`launchSettings.json`, seguindo o padrão já usado no projeto). No startup, o backend verifica se essa variável existe antes de tentar resolver a connection string do ambiente pedido.

### 7.2 Seleção manual do ambiente: `UseConnectionString(...)`

O backend nunca infere o ambiente automaticamente (não usa só `ASPNETCORE_ENVIRONMENT` para decidir o banco) — a escolha é sempre manual e explícita, via um método chamado no início do bootstrap (`Program.cs`) que recebe qual ambiente usar e resolve a connection string a partir da variável de ambiente correspondente:

```csharp
builder.UseConnectionString("DEV"); // ou "HOM", "PRO"
```

- `UseConnectionString(env)` lê `<NOME-DO-APP>-{DEV|HOM|PRO}` de acordo com o parâmetro recebido e configura o `DbContext`/`IConfiguration` com essa connection string.
- Método único, reaproveitado por todo sistema criado — não recriar essa lógica ad-hoc em cada projeto.

No Angular, a mesma lógica se aplica ao proxy: o sistema tem uma configuração de proxy por ambiente (ex.: `proxy.dev.conf.json`, `proxy.hom.conf.json`, `proxy.prod.conf.json`), cada uma apontando para a API do ambiente correspondente, e a seleção de qual usar também é feita chamando explicitamente, no bootstrap do front, um método equivalente (ex.: `useConnectionString('DEV')`) — nunca de forma automática/implícita.

## 8. Frontend: skill Angular obrigatória + esquema de cores alternativo para monitores antigos

- Sempre que o projeto tiver frontend (existir ou for criada uma pasta `front/` com Angular), a skill global `angular-developer` deve ser acionada para gerar, editar ou revisar esse código — nunca escrever/alterar Angular sem passar por ela.
- Além do esquema de cores principal (definido pela logo da marca ou especificamente pelo projeto), todo projeto com frontend deve ter um **segundo esquema de cores**, dedicado ao melhor funcionamento em monitores mais antigos/limitados (ex.: VGA) — priorizando alto contraste, poucas cores próximas entre si (evitar gradientes/tons muito próximos que "lavam" em telas de baixa fidelidade de cor) e boa legibilidade em baixa resolução/profundidade de cor.
- Esse esquema alternativo é definido como tema selecionável (ex.: `data-theme`/classe no `<html>` ou variável de tema no Design System Angular), não como substituição do tema principal — o usuário escolhe qual usar.
- As cores de ambos os esquemas seguem a regra 2 e a regra 6: nenhum valor de cor solto inline — todo hex/token de cor vive no `*.constants.ts` (ou nos tokens do Design System) da feature/tema correspondente.

## 9. Domain (C#): informação sensível sempre gerada via `EncryptedValue`

Nenhuma entidade do Domain cria sua própria forma de guardar ou proteger um campo sensível (senha, segredo, token, chave de API, credencial de acesso a um sistema/ativo externo etc.). Todo campo desse tipo, em qualquer entidade, reaproveita `EncryptedValue` (`Domain/SharedContext/Security`) — o Value Object que centraliza a cifragem AES-256-GCM — para gerar o valor que efetivamente vai para o banco.

- **Nunca**: um Value Object novo que guarda o segredo em texto puro, uma hash reimplementada à mão (`SHA256`/`BCrypt`/etc. chamada diretamente na entidade), ou uma segunda rotina de cifragem paralela à de `EncryptedValue` — isso duplica a regra 2 (fonte única de verdade) e multiplica a superfície de risco de segurança do sistema.
- **Sempre**: a propriedade do campo sensível é do tipo `EncryptedValue?` (ou `EncryptedValue`, se obrigatório), populada com `EncryptedValue.Create(rawValue, keys)` a partir do texto original recebido em `Create`/`Change<Field>` da entidade dona — o texto puro nunca é atribuído direto a uma propriedade `string`. Exemplo já aplicado: `User.TwoFactorSecret`.
- **Nome do campo**: descreve o dado guardado (`PasswordHash`, `ApiKey`, `SecretToken`...), não a implementação — mas como `EncryptedValue` cifra de forma reversível (`Decrypt(keys)`, não é hash unidirecional), evite nomear o campo como `*Hash` a menos que o negócio realmente só precise comparar o valor (nunca recuperá-lo em texto puro); quando o valor precisa ser revelado depois, prefira um nome que não sugira hash.
- Vale a mesma fronteira da regra 5: `Commands`/`Requests`/`DTOs` da Application/Api continuam com `string` puro — só o Domain vê `EncryptedValue`. Ler o segredo original fora do V.O. é sempre explícito via `Decrypt(keys)`, nunca via `.Value` (que expõe o payload cifrado, não o texto original).

- **Exceção — tokens de busca** (refresh token, confirmação de e-mail, redefinição de senha, sessão temporária de 2FA): são apenas comparados, nunca lidos de volta, e precisam ser pesquisáveis. Grave só o hash (`TokenHasher`), não a cifra: um valor cifrado muda a cada gravação e não pode ser pesquisado.

## 10. Frontend Angular: Padrão Brasil (regra vinculante)

Todo código de frontend Angular, templates, pipes, services, formulários, testes e textos exibidos ao usuário devem seguir o padrão abaixo **sem exceção**.

> Convivência com as regras 1, 2 e 6: identificadores em inglês; o texto visível ao usuário é sempre pt-BR; formatos (`'dd/MM/yyyy'`, `'America/Sao_Paulo'`, `'pt-BR'`, `'BRL'`) são valores estáticos e vivem em `*.constants.ts`, nunca soltos nos pipes e services.
>
> Os helpers desta regra **ainda não existem** no projeto: crie-os no primeiro uso.

### 10.1 Idioma

- ✅ Todo o frontend em **Português do Brasil (pt-BR)**.
- ✅ Textos de UI, mensagens de erro, toasts, modais, labels, placeholders, e-mails e notificações → **pt-BR**.
- ✅ Nomes técnicos consagrados (`id`, `createdAt`, `userId`) podem ficar em inglês, mas **todo texto visível ao usuário é pt-BR**.
- ✅ Tratamento: **"você"** (nunca "tu" ou "vós").
- ❌ Proibido misturar idiomas na interface.

### 10.2 Fuso horário

- ✅ Fuso oficial do frontend: **America/Sao_Paulo** (Horário de Brasília).
- ✅ Toda data recebida da API (ISO UTC) **deve ser convertida** para America/Sao_Paulo antes de exibir.
- ✅ Nunca confie no fuso do navegador do usuário.
- ✅ Backend/API pode devolver UTC — o frontend é o **único responsável** pela conversão e formatação.

Configuração global do locale — **`src/app/app.config.ts`**:

```ts
import { ApplicationConfig, LOCALE_ID } from '@angular/core';
import { registerLocaleData } from '@angular/common';
import localePtBr from '@angular/common/locales/pt';

registerLocaleData(localePtBr, 'pt-BR');

export const appConfig: ApplicationConfig = {
  providers: [
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    // ... outros providers
  ],
};
```

> ⚠️ `LOCALE_ID` sozinho **não** ajusta fuso horário. O `DatePipe` usa o fuso da máquina/navegador por padrão. Por isso existe o `TimezoneService` (seção 10.8).

### 10.3 Formato de data e hora

- ✅ **Data:** `dd/MM/yyyy` → `03/10/2026`
- ✅ **Hora:** `HH:mm` (24h) → `23:59`
- ✅ **Data + Hora:** `dd/MM/yyyy HH:mm` → `03/10/2026 23:59`
- ✅ **Data + Hora + Segundos:** `dd/MM/yyyy HH:mm:ss`
- ✅ **Data por extenso:** `03 de outubro de 2026`

A conversão de fuso é **sempre** feita pelo `TimezoneService`, ou pelos pipes que o usam (seção 10.8). O `DatePipe` do Angular **não aceita nome IANA** como fuso (`'America/Sao_Paulo'` é ignorado sem erro e a data sai no fuso da máquina).

```html
<!-- ✅ Correto -->
{{ createdAt | dateTimeBr }}

<!-- ❌ Errado: depende do fuso do navegador -->
{{ createdAt | date: 'dd/MM/yyyy HH:mm' }}
<!-- ❌ Errado: o nome IANA é ignorado -->
{{ createdAt | date: 'dd/MM/yyyy HH:mm' : 'America/Sao_Paulo' }}
```

### 10.4 Valores monetários

- ✅ **Todo campo de valor DEVE aparecer no formato:** `R$ 0,00`
- ✅ Separador de milhar: **ponto** (`.`); separador decimal: **vírgula** (`,`)
- ✅ **Sempre 2 casas decimais**, mesmo que sejam `.00`
- ✅ Símbolo `R$` seguido de **espaço** antes do número
- ✅ Negativos: `-R$ 1.234,56` (sinal antes)

```html
<!-- ✅ Recomendado: pipe próprio (seção 10.8) -->
{{ valor | brl }}
<!-- R$ 0,00 -->

<!-- ✅ Alternativa: CurrencyPipe direto, sempre com locale e código explícitos -->
{{ valor | currency:'BRL':'symbol':'1.2-2':'pt-BR' }}
<!-- R$ 0,00 -->

{{ valorNegativo | currency:'BRL':'symbol':'1.2-2':'pt-BR' }}
<!-- -R$ 1.234,56 -->

<!-- ❌ Errado: sem locale explícito (pode variar) -->
{{ valor | currency }}
```

### 10.5 Números e percentuais

- Separador de milhar: `.` → `1.234.567`
- Separador decimal: `,` → `12,5`
- Percentual: `12,5%`

```html
{{ 1234.5 | number:'1.2-2' }}    <!-- 1.234,50 -->
{{ 0.125  | percent:'1.2-2' }}   <!-- 12,50% -->
```

### 10.6 Tabela de formatação — regras de exibição

| Tipo | Formato obrigatório | Exemplo |
|---|---|---|
| Moeda | `R$ 0,00` | `R$ 1.234,56` |
| Data | `dd/MM/yyyy` | `03/10/2026` |
| Hora | `HH:mm` | `23:59` |
| Data+Hora | `dd/MM/yyyy HH:mm` | `03/10/2026 23:59` |
| Número | `1.234,56` | `1.234,56` |
| Percentual | `0,00%` | `12,50%` |
| CPF | `000.000.000-00` | `123.456.789-00` |
| CNPJ | `00.000.000/0000-00` | `12.345.678/0001-00` |
| CEP | `00000-000` | `01310-100` |
| Telefone | `(00) 00000-0000` | `(11) 91234-5678` |

- ✅ Toda formatação passa por **pipes** ou **helpers centralizados**.
- ❌ Proibido `toFixed`, `split('.')`, `replace(',', '.')` fora dos helpers.

### 10.7 Formulários e máscaras

- ✅ Campos monetários DEVEM usar máscara (`ngx-currency`, `ngx-mask` ou equivalente).
- ✅ Campos de data DEVEM usar datepicker com locale `pt-BR`.
- ✅ Inputs exibem valores já formatados em pt-BR (`R$ 0,00`, `03/10/2026`).

Angular Material — datepicker em pt-BR (`app.config.ts`):

```ts
import { MAT_DATE_LOCALE } from '@angular/material/core';

export const appConfig: ApplicationConfig = {
  providers: [
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    { provide: MAT_DATE_LOCALE, useValue: 'pt-BR' },
  ],
};
```

### 10.8 Helpers obrigatórios (Angular)

**`TimezoneService`** — conversão para America/Sao_Paulo (`src/app/core/services/timezone.service.ts`):

```ts
import { Injectable } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class TimezoneService {
  private readonly tz = 'America/Sao_Paulo';

  /** Retorna um Date ajustado para America/Sao_Paulo */
  toBrasilia(value: Date | string): Date {
    const d = typeof value === 'string' ? new Date(value) : value;
    const wallClock = d.toLocaleString('en-US', { timeZone: this.tz });
    return new Date(wallClock);
  }

  /** Retorna Date de agora no fuso do projeto */
  now(): Date {
    return this.toBrasilia(new Date());
  }
}
```

**`BrlPipe`** — moeda em `R$ 0,00` (`src/app/shared/pipes/brl.pipe.ts`):

```ts
import { Pipe, PipeTransform } from '@angular/core';
import { CurrencyPipe } from '@angular/common';

@Pipe({ name: 'brl', standalone: true })
export class BrlPipe implements PipeTransform {
  private currencyPipe = new CurrencyPipe('pt-BR');

  transform(value: number | string | null | undefined): string {
    const n = Number(value ?? 0);
    return (
      this.currencyPipe.transform(n, 'BRL', 'symbol', '1.2-2', 'pt-BR') ??
      'R$ 0,00'
    );
  }
}
```

**`DateBrPipe`** — data em `dd/MM/yyyy` (`src/app/shared/pipes/date-br.pipe.ts`):

```ts
import { Pipe, PipeTransform, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TimezoneService } from '../../core/services/timezone.service';

@Pipe({ name: 'dateBr', standalone: true })
export class DateBrPipe implements PipeTransform {
  private datePipe = new DatePipe('pt-BR');
  private tz = inject(TimezoneService);

  transform(value: Date | string | null | undefined): string {
    if (!value) return '';
    return this.datePipe.transform(this.tz.toBrasilia(value), 'dd/MM/yyyy') ?? '';
  }
}
```

**`DateTimeBrPipe`** — data + hora em `dd/MM/yyyy HH:mm` (`src/app/shared/pipes/date-time-br.pipe.ts`):

```ts
import { Pipe, PipeTransform, inject } from '@angular/core';
import { DatePipe } from '@angular/common';
import { TimezoneService } from '../../core/services/timezone.service';

@Pipe({ name: 'dateTimeBr', standalone: true })
export class DateTimeBrPipe implements PipeTransform {
  private datePipe = new DatePipe('pt-BR');
  private tz = inject(TimezoneService);

  transform(value: Date | string | null | undefined): string {
    if (!value) return '';
    return (
      this.datePipe.transform(
        this.tz.toBrasilia(value),
        'dd/MM/yyyy HH:mm'
      ) ?? ''
    );
  }
}
```

Uso no template:

```html
<p>Total: {{ pedido.total | brl }}</p>
<p>Data: {{ pedido.criadoEm | dateBr }}</p>
<p>Última atualização: {{ pedido.atualizadoEm | dateTimeBr }}</p>
```

### 10.9 Testes obrigatórios

Todo PR deve conter testes cobrindo:

- [ ] `BrlPipe` retorna `R$ 0,00` para `null`, `undefined` e `0`
- [ ] `BrlPipe` retorna `R$ 1.234,56`
- [ ] `BrlPipe` retorna `-R$ 1.234,56` para negativos
- [ ] `DateBrPipe` converte UTC → America/Sao_Paulo corretamente
- [ ] `DateTimeBrPipe` respeita `HH:mm` com zero à esquerda
- [ ] `TimezoneService.toBrasilia` mantém hora correta na virada de DST (quando aplicável)

### 10.10 Checklist de PR (frontend)

- [ ] `LOCALE_ID = 'pt-BR'` configurado em `app.config.ts`
- [ ] `registerLocaleData(localePtBr)` chamado
- [ ] Nenhum texto em inglês visível ao usuário
- [ ] Nenhum uso de `new Date()` sem conversão para `America/Sao_Paulo`
- [ ] Todas as datas em `dd/MM/yyyy HH:mm` com fuso explícito
- [ ] Todos os valores em `R$ 0,00` via `BrlPipe`
- [ ] Uso dos pipes customizados (nunca formatação inline)
- [ ] Testes passando

### 10.11 Regras de ouro (resumo)

1. `LOCALE_ID = 'pt-BR'` no app inteiro.
2. **Toda data exibida** passa por `TimezoneService` → `America/Sao_Paulo`.
3. **Todo valor exibido** passa por `BrlPipe` → `R$ 0,00`.
4. **Nunca** confie no fuso do navegador — passe sempre explicitamente.
5. **Centralize** — nada de formatação espalhada pelo código.

### 10.12 Referências

- **i18n** / **l10n** — Internacionalização / Localização
- **Angular `LOCALE_ID`** — token de injeção do locale
- **`registerLocaleData`** — carrega dados do locale (`pt-BR`)
- **`DatePipe`** — o 3º parâmetro aceita só deslocamento (`-0300`), não nome IANA
- **`CurrencyPipe`** — locale + código da moeda (`BRL`)
- **IANA TZ** — `America/Sao_Paulo`; **BCP 47** — `pt-BR`

> ⚠️ Qualquer exceção a esta regra precisa ser aprovada via ADR (Architecture Decision Record) e registrada no repositório.

## 11. Frontend Angular: Mobile First + Tailwind, 100% responsivo (regra vinculante)

Regra geral para **todo** frontend Angular deste repositório (`front/`), novo ou existente. Ao criar, editar ou revisar qualquer tela/componente, ajuste-o para seguir o padrão abaixo; ao adotar a regra em um projeto existente, o projeto inteiro deve ser migrado, não apenas as telas tocadas.

- **Tailwind CSS é o mecanismo de estilo/responsividade** do frontend. Layout, espaçamento, tipografia e breakpoints são feitos com utilitários Tailwind nos templates; CSS próprio só quando o Tailwind não cobrir o caso (e mesmo assim sem media queries `max-width`).
- **Mobile first**: o estilo base (sem prefixo) é o da menor tela. Telas maiores só *acrescentam/sobrescrevem* com os prefixos `sm:`, `md:`, `lg:`, `xl:`, `2xl:` (sempre `min-width`, do menor para o maior). Proibido desenhar primeiro para desktop e "encolher" depois (nada de `max-*:` como estratégia principal, nem media queries `max-width` em CSS).
- **100% responsivo, em qualquer tela**: nenhuma tela pode ter scroll horizontal indesejado, conteúdo cortado, elementos sobrepostos ou alvos de toque inacessíveis, de ~320px de largura até monitores ultrawide.
  - Larguras fluidas (`w-full`, `max-w-*`, `flex`, `grid`, `gap-*`) em vez de larguras fixas em `px`; limitar a largura máxima do conteúdo em telas grandes com `max-w-*` + `mx-auto`.
  - Grids/colunas colapsam: 1 coluna no mobile (`grid-cols-1`), aumentando por breakpoint (`sm:grid-cols-2 lg:grid-cols-4`).
  - Tabelas e listas largas têm alternativa para telas pequenas (cards empilhados ou container com `overflow-x-auto` isolado), nunca estourando a página.
  - Navegação adaptativa: menu compacto/off-canvas (hambúrguer) no mobile, expandido a partir de `md:`/`lg:`.
  - Alvos de toque com no mínimo ~44×44px (`min-h-11 min-w-11`), tipografia legível sem zoom (base ≥ 16px em inputs, evita zoom automático no iOS), imagens/mídia fluidas (`max-w-full h-auto`).
  - `<meta name="viewport" content="width=device-width, initial-scale=1">` presente no `index.html`; usar unidades de viewport dinâmicas (`dvh`) em vez de `vh` para alturas de tela cheia.
- **Breakpoints e valores em um só lugar**: breakpoints customizados, cores, espaçamentos e fontes do tema ficam na configuração do Tailwind (`@theme` em `front/src/theme.css`) e nos `*.constants.ts` (regras 2, 6 e 8) — nada de valores soltos duplicados. Os dois esquemas de cores (principal e alto contraste, regra 8) devem ser expostos como tokens/variáveis do Tailwind e funcionar em todos os breakpoints.
- **Convivência com as demais regras**: textos de UI continuam em pt-BR e formatados pelo Padrão Brasil (regra 10); o código Angular continua passando pela skill `angular-developer` (regra 8), que cobre a integração com Tailwind.
- **Validação**: toda tela entregue deve ser conferida em, no mínimo, ~360px (mobile), ~768px (tablet) e ~1280px+ (desktop) antes de ser considerada pronta.

## 12. Checklist ao gerar/editar código

1. Antes de escrever um valor estático (comprimento, precisão, nome de coluna/rota/tabela, mensagem, default, chave de config), verifique se ele já existe em algum `*Constants`. Se existir, reutilize por referência.
2. Se a classe/feature ainda não tem arquivo de constantes, crie um dentro da subpasta `*Consts` da pasta correspondente (regra 3) antes de adicionar o literal — não deixe para depois, e não crie o arquivo solto na pasta.
3. Nunca copie o mesmo valor literal em dois lugares "para não precisar importar" — sempre importe/referencie a constante existente.
4. Todo `if` de corpo único vai sem chaves (regra 4).
5. Todo campo de entidade do Domain com alguma regra de negócio nasce como Value Object, não como primitivo solto (regra 5) — nunca adicione um `string`/`decimal`/`int` a uma entidade e deixe a validação inline no método `Create`/`Update`.
6. Todo sistema novo com front e back tem as 3 variáveis de ambiente `<NOME-DO-APP>-DEV/HOM/PRO`, funciona tanto via `docker-compose` quanto via `dotnet watch run` local, e tem a seleção de ambiente feita manualmente por `UseConnectionString(...)` (back) e seu equivalente de proxy (front) — nunca inferida automaticamente (regra 7).
7. Se o projeto tem frontend, use a skill `angular-developer` para qualquer código Angular e garanta que exista o esquema de cores alternativo para monitores antigos, além do principal (regra 8).
8. Todo campo sensível (senha, segredo, token, chave de API, credencial de acesso externo) usa `EncryptedValue` (`Domain/SharedContext/Security`) para gerar o valor armazenado — nunca uma cifragem/hash própria da entidade (regra 9).
9. Todo frontend Angular segue o Padrão Brasil: pt-BR, fuso America/Sao_Paulo via `TimezoneService`, moeda `R$ 0,00` via `BrlPipe`, datas via `DateBrPipe`/`DateTimeBrPipe`, com os testes e o checklist de PR da regra 10.
10. Todo frontend Angular é Mobile First com Tailwind e 100% responsivo: estilo base para a menor tela, `sm:`/`md:`/`lg:`/`xl:` só para ampliar, sem larguras fixas nem scroll horizontal, validado em ~360px, ~768px e ~1280px+ (regra 11).
