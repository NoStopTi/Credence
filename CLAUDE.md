# Convenções de código — C# e Angular

Estas regras se aplicam sempre que código C# (`back/`) ou Angular (`front/`) for gerado, editado ou revisado neste repositório.

> **Convenções centrais compartilhadas**: este arquivo é específico deste projeto. Sempre que gerar, editar ou revisar código aqui, consulte e siga também o arquivo central de convenções `D:\Pastas\TECNICA\Projects\mds\CLAUDE.md`, compartilhado por todos os projetos da pasta `Projects`. Em caso de conflito, a regra específica deste projeto (abaixo) prevalece sobre a regra equivalente do arquivo central; toda regra do arquivo central que não tiver equivalente aqui continua valendo normalmente.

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
  - **Contexto com mais de uma entidade, cada uma dona dos seus próprios Value Objects** (padrão já usado em `FinancialContext`, onde `Sales/` e `ExtraServices/` isolam cada entidade filha do agregado): cada entidade ganha sua própria subpasta física dentro do contexto (`Domain/<Context>/<Entity>/`), com a classe da entidade na raiz dessa subpasta e uma subpasta `ValueObjects/` dedicada só aos V.O.s dela — nunca uma pasta `ValueObjects/` única compartilhada por mais de uma entidade, e nunca um V.O. solto ao lado do arquivo da entidade dentro dessa subpasta. O objetivo é manter os V.O.s sempre separados fisicamente (a) da classe da entidade dona e (b) dos V.O.s de qualquer outra entidade do mesmo contexto. A subpasta implica namespace filho, seguindo a mesma convenção de namespace-por-pasta da regra 3: `<ProjectNamespace>.Domain.FinancialContext.Sales` para a entidade, `<ProjectNamespace>.Domain.FinancialContext.Sales.ValueObjects` para os V.O.s dela.
  - Quando um contexto de entidade única ganha uma segunda entidade dona de Value Objects (ex.: um agregado que passa a ter entidades filhas com campos próprios, do jeito que `Financial` passou a ter `Sales` e `Services`), migre a estrutura para o padrão de múltiplas entidades acima antes de adicionar os novos V.O.s — não deixe V.O.s de entidades diferentes soltos na mesma pasta de contexto.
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

Nenhuma entidade do Domain cria sua própria forma de guardar ou proteger um campo sensível (senha, segredo, token, chave de API, credencial de acesso a um sistema/ativo externo etc.). Todo campo desse tipo, em qualquer entidade, reaproveita `EncryptedValue` (`PasswordManagerContext`) — o mesmo Value Object que já centraliza a cifragem AES-256-GCM usada por `PasswordManager` — para gerar o valor que efetivamente vai para o banco.

- **Nunca**: um Value Object novo que guarda o segredo em texto puro, uma hash reimplementada à mão (`SHA256`/`BCrypt`/etc. chamada diretamente na entidade), ou uma segunda rotina de cifragem paralela à de `EncryptedValue` — isso duplica a regra 2 (fonte única de verdade) e multiplica a superfície de risco de segurança do sistema.
- **Sempre**: a propriedade do campo sensível é do tipo `EncryptedValue?` (ou `EncryptedValue`, se obrigatório), populada com `EncryptedValue.Create(rawValue)` a partir do texto original recebido em `Create`/`Change<Field>` da entidade dona — o texto puro nunca é atribuído direto a uma propriedade `string`. Exemplo já aplicado: `ITAsset.PasswordHash` (credencial de acesso ao ativo de TI).
- **Nome do campo**: descreve o dado guardado (`PasswordHash`, `ApiKey`, `SecretToken`...), não a implementação — mas como `EncryptedValue` cifra de forma reversível (`Decrypt()`/`Reveal()`, não é hash unidirecional), evite nomear o campo como `*Hash` a menos que o negócio realmente só precise comparar o valor (nunca recuperá-lo em texto puro); quando o valor precisa ser revelado depois, prefira um nome que não sugira hash.
- Vale a mesma fronteira da regra 5: `Commands`/`Requests`/`DTOs` da Application/Api continuam com `string` puro — só o Domain vê `EncryptedValue`. Ler o segredo original fora do V.O. é sempre explícito via `Decrypt()`/`Reveal()`, nunca via `.Value` (que expõe o payload cifrado, não o texto original).

- **Exceção — tokens de busca** (refresh token, confirmação de e-mail, redefinição de senha, sessão temporária de 2FA): são apenas comparados, nunca lidos de volta, e precisam ser pesquisáveis. Grave só o hash (`TokenHasher`), não a cifra: um valor cifrado muda a cada gravação e não pode ser pesquisado.

## 10. Checklist ao gerar/editar código

1. Antes de escrever um valor estático (comprimento, precisão, nome de coluna/rota/tabela, mensagem, default, chave de config), verifique se ele já existe em algum `*Constants`. Se existir, reutilize por referência.
2. Se a classe/feature ainda não tem arquivo de constantes, crie um dentro da subpasta `*Consts` da pasta correspondente (regra 3) antes de adicionar o literal — não deixe para depois, e não crie o arquivo solto na pasta.
3. Nunca copie o mesmo valor literal em dois lugares "para não precisar importar" — sempre importe/referencie a constante existente.
4. Todo `if` de corpo único vai sem chaves (regra 4).
5. Todo campo de entidade do Domain com alguma regra de negócio nasce como Value Object, não como primitivo solto (regra 5) — nunca adicione um `string`/`decimal`/`int` a uma entidade e deixe a validação inline no método `Create`/`Update`.
6. Todo sistema novo com front e back tem as 3 variáveis de ambiente `<NOME-DO-APP>-DEV/HOM/PRO`, funciona tanto via `docker-compose` quanto via `dotnet watch run` local, e tem a seleção de ambiente feita manualmente por `UseConnectionString(...)` (back) e seu equivalente de proxy (front) — nunca inferida automaticamente (regra 7).
7. Se o projeto tem frontend, use a skill `angular-developer` para qualquer código Angular e garanta que exista o esquema de cores alternativo para monitores antigos, além do principal (regra 8).
8. Todo campo sensível (senha, segredo, token, chave de API, credencial de acesso externo) usa `EncryptedValue` do `PasswordManagerContext` para gerar o valor armazenado — nunca uma cifragem/hash própria da entidade (regra 9).
