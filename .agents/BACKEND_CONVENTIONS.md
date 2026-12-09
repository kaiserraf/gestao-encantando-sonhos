# BACKEND_CONVENTIONS.md — GesApi (para agentes de IA)

Escopo: `GesApi/`. Complementa `AGENTS.md`, `.agents/DESENV_RULES.md` e `docs/backend.md`.
Precedência em conflito: `DESENV_RULES.md` > este arquivo > código vizinho.
Termos: **MUST** = obrigatório · **NEVER** = proibido · **ASK** = pedir confirmação antes.

## 0. Fluxo obrigatório

1. Ler `DESENV_RULES.md` e `docs/backend.md`.
2. Abrir um recurso parecido e **copiar a estrutura** (`Meals` = leitura simples; `Tickets` = CRUD completo).
3. Alterar somente o escopo pedido. Problema fora do escopo: **avisar, não corrigir** (ver §14).
4. Ao final: `dotnet build`, atualizar `docs/backend.md` e `json/` quando aplicável, informar arquivos alterados.
5. ASK antes de qualquer mudança em banco, migrations, autenticação ou autorização.

## 1. Stack (fixa)

- ASP.NET Core Web API `net10.0`, Controllers MVC com `[ApiController]` (sem Minimal API).
- `Nullable` **desabilitado**; `ImplicitUsings` habilitado.
- EF Core `10.0.13` + Npgsql `10.0.3` (PostgreSQL). JWT Bearer `10.0.13`. BCrypt.Net-Next `4.2.0` (cost 12). Swagger só em `Development`.
- Comandos (dentro de `GesApi/`): `dotnet build` · `dotnet run --launch-profile http` (`http://localhost:5192`) · `dotnet ef migrations add <NomePascalCase>`.
- NEVER instalar/atualizar pacote NuGet sem autorização.

## 2. Idioma

| O quê | Idioma |
|---|---|
| Identificadores, nomes de arquivo | Inglês |
| Mensagem de erro ao cliente | Português, MAIÚSCULAS quando seguir o padrão (`"CPF OU SENHA INVALIDOS"`) |
| Comentários | Português |

## 3. Arquitetura

```
Controller -> Service -> Data -> GesContext (EF Core)
```

| Camada | Pasta | Faz | NEVER |
|---|---|---|---|
| Controller | `src/<modulo>/controllers` | HTTP, binding, exceção → status | regra de negócio; acessar `GesContext` ou `IXxxData` |
| Service | `src/<modulo>/services` (`servicesinterface`) | regra de negócio, montar entidade, entidade → DTO | devolver entidade EF |
| Data | `src/<modulo>/data` (`datainterface`) | acesso ao banco via `GesContext` | regra de negócio |
| DTOs | `src/<modulo>/dtos/<recurso>` | `*Req`, `*Res`, `*ReqRes`, `*Filter(s)` | criar DTO fora desta pasta |
| Models | `src/shared/data/modelsefcore` | entidades EF Core e enums | — |
| Utils | `src/shared/utils` (`exceptions`, `utilsinterfaces`) | cripto, JWT, exceções | — |
| Config | `src/shared/config` | `GesContext` | — |

Módulos disponíveis em `GesApi/src/` (todas as pastas em **minúsculo**):
- `feijoada/`: gestão de ingressos, compradores e refeições (`Buyers`, `Meals`, `Tickets`).
- `estoque/`: módulo de estoque (estrutura pronta em camadas).
- `financeiro/`: módulo financeiro (estrutura pronta em camadas).
- `shared/`: recursos transversais (`GesContext`, `modelsefcore`, `UserAuth`, `Employees`, `utils`).

```text
GesApi/src/
├── Program.cs
├── feijoada/
│   ├── controllers/
│   ├── data/datainterface/
│   ├── dtos/{buyer,meal,ticket}/
│   └── services/servicesinterface/
├── estoque/{controllers,data,dtos,services}/
├── financeiro/{controllers,data,dtos,services}/
└── shared/
    ├── config/
    ├── controllers/
    ├── data/{datainterface,modelsefcore}/
    ├── dtos/{employee,user}/
    ├── services/servicesinterface/
    └── utils/{exceptions,utilsinterfaces}/
```

Recurso novo MUST gerar (dentro do módulo correspondente, mantendo pastas em minúsculo): Controller, `IXxxService` + `XxxService`, `IXxxData` + `XxxData`, entidade em `shared/data/modelsefcore/` + `DbSet` em `GesContext`, DTOs em `<modulo>/dtos/<recurso>/`, registro DI em `Program.cs`, migration (não aplicada), seção em `docs/backend.md`, exemplo em `json/`.

## 4. Estilo C#

- Chaves na **mesma linha** (`public class X {`, `if (...) {`), inclusive em `namespace X {`. `.editorconfig`: `csharp_new_line_before_open_brace = none`.
- 4 espaços. Namespace com chaves (NEVER file-scoped). Um tipo por arquivo; nome do arquivo = nome do tipo.
- DI por construtor + campo `private readonly _camelCase`. NEVER primary constructor.
- Métodos assíncronos: `async Task<T>` + `await`. NEVER sufixo `Async` no nome.
- Preferir `bool` (existe `Boolean` em código legado; não replicar).
- Interface: prefixo `I`; membros com `public`.
- Ids: `long` em `Buyer`, `Ticket`, `Employee`; `int` em `Meal` e `RefreshTokens`. Constraint da rota acompanha: `{id:long}` / `{id:int}`.
- Argumentos nomeados ao construir objetos com muitos parâmetros.
- Namespaces: copiar o dos arquivos vizinhos da mesma pasta (existem `gesApi.*` e `GesApi.*` misturados). NEVER renomear namespace sem pedido.

## 5. Nomenclatura

| Elemento | Regra | Exemplo |
|---|---|---|
| Controller | `<Recursos>Controller` (plural) | `TicketsController` |
| Rota | `[Route("[controller]")]` | `/Tickets` |
| Service | `<Recurso>Service` + `I<Recurso>Service` | `TicketService` |
| Data | `<Recurso>Data` + `I<Recurso>Data` | `BuyerData` |
| Entidade | PascalCase singular | `Ticket` |
| DTO entrada / saída / ambos | `XReq` / `XRes` / `XReqRes` | `TicketReq`, `MealRes`, `BuyerReqRes` |
| DTO filtro | `XFilter` / `XFilters` | `BuyerFilter` |
| Exceção | `<Motivo>Exception` | `CpfExistsException` |
| Campo privado | `_camelCase` | `_ticketData` |

Métodos CRUD (`<X>` = recurso):

| Operação | Controller | Service | Data |
|---|---|---|---|
| Criar | `CreateNew<X>` | `Create<X>` | `Create<X>` |
| Lote | `CreateNew<X>sBatch` | `Create<X>sBatch` | `Create<X>sBatch` |
| Listar | `ReadAll<X>s` | `ReadAll<X>s` | `ReadAll<X>s` |
| Por id | `Read<X>ById` | `Read<X>ById` | `Read<X>ById` |
| Filtrar | `Read<X>sByFilter` | `Read<X>sByFilter` | `Read<X>sByFilter` |
| Atualizar | `Update<X>ById` | `Update<X>ById` | `Update<X>ById` |
| Excluir | `Delete<X>ById` | `Delete<X>ById` | `Delete<X>ById` |

## 6. Controllers

```csharp
[ApiController]
[Route("[controller]")]
public class MealsController : ControllerBase {
    private readonly IMealService _mealService;
    public MealsController(IMealService mealService) {
        _mealService = mealService;
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> ReadMealById([FromRoute] int id) {
        try {
            MealRes res = await _mealService.ReadMealById(id);
            return Ok(res);
        }
        catch (KeyNotFoundException knfe) {                       // específico primeiro
            return StatusCode(StatusCodes.Status404NotFound, knfe.Message);
        }
        catch (Exception e) when (e is DbUpdateException or OperationCanceledException) {
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }
}
```

MUST:
- Retorno `Task<IActionResult>`. Binding explícito: `[FromBody]`, `[FromRoute]`, `[FromQuery]`.
- Criação → `Created("", res)`. Leitura/atualização → `Ok(res)`. Exclusão → `Ok("DELETED")`.
- Atualização e baixa são `POST` com id na rota. NEVER usar `PUT`/`PATCH` (padrão atual do projeto).
- Rotas fixas: `""`, `"{id:long}"`, `"Filter"`, `"batch"`; auth: `Register`, `Login`, `Logout`, `RefreshToken`.
- Validação trivial de entrada (ex.: lista vazia) pode usar `BadRequest("mensagem")` no controller.
- NEVER devolver stack trace; apenas `e.Message`.
- Endpoint novo MUST considerar autorização por perfil (`[Authorize]` ainda está comentado nos controllers).

Mapa exceção → status:

| Exceção | Status | Lançada por |
|---|---|---|
| `CpfExistsException`, `IncorrectException` | 400 | Service |
| `RefreshTokenNotFindException`, `InvalidRefreshTokenException` | 401 | Service |
| `KeyNotFoundException` | 404 | Service ou Data |
| `DbUpdateException`, `OperationCanceledException` | 500 | EF Core |

Registro não encontrado em leitura/atualização/exclusão por id MUST lançar `KeyNotFoundException` (modelo correto: `MealService.ReadMealById`).

Exceção customizada nova: pasta `shared/utils/exceptions`, 3 construtores (vazio, `message`, `message + inner`), mapeada no controller.

## 7. Services

```csharp
public class MealService : IMealService {
    private readonly IMealData _mealData;
    public MealService(IMealData mealData) {
        _mealData = mealData;
    }

    public async Task<MealRes> ReadMealById(int id) {
        Meal meal = await _mealData.ReadMealById(id);
        if (meal is null) throw new KeyNotFoundException("REFEIÇÃO NÃO ENCONTRADA");
        return TransformToResponse(meal);
    }

    public static MealRes TransformToResponse(Meal meal) {   // sempre static e público no Service
        return new MealRes(meal.Id, meal.MealName, meal.Items, meal.Price);
    }
}
```

MUST:
- Devolver DTO via `TransformToResponse`. Listas: `data.Select(TransformToResponse).ToList()`.
- Montar a entidade a partir do DTO e definir valores controlados pelo servidor (`BuyDate = DateTime.UtcNow`, `ClearedDate`).
- Regras de negócio (limites, "baixa só uma vez", perfis) ficam aqui.
- Depender só de interfaces (`IXxxData`, `ICryptData`, `IAuthenticateUser`).

## 8. Data

```csharp
public class TicketData : ITicketsData {
    private readonly GesContext _context;
    public TicketData(GesContext context) {
        _context = context;
    }

    public async Task<List<Ticket>> ReadTicketsByFilter(TicketFilters ticket) {
        IQueryable<Ticket> query = _context.Tickets.AsNoTracking();
        if(ticket.Cleared.HasValue) query = query.Where(t => t.Cleared == ticket.Cleared.Value);
        if(ticket.BuyDateStart.HasValue) query = query.Where(t => t.BuyDate >= ticket.BuyDateStart.Value);
        return await query.OrderByDescending(t => t.BuyDate).ToListAsync();
    }
}
```

MUST:
- Usar apenas `GesContext` (injetado por construtor).
- Leitura: `AsNoTracking()` + `OrderBy`/`OrderByDescending` explícito.
- Filtro opcional: `if (x.HasValue) query = query.Where(...)`; `string` → `if (x is not null)`.
- Todo método que escreve MUST chamar `await _context.SaveChangesAsync()`. NEVER `SaveChanges()` síncrono em método `async`.
- Alterar/excluir por id: `FindAsync(id)`; `null` → `throw new KeyNotFoundException("MENSAGEM")`.
- Transação explícita somente em lote: `BeginTransactionAsync` → `CommitAsync`; no `catch` → `RollbackAsync` + `throw;`.
- Relação: `.Include(x => x.Relacao)`.

## 9. Entidades (`shared/data/modelsefcore`)

- Propriedades públicas `{ get; set; }`.
- Relações por `[ForeignKey(nameof(...))]` + propriedade de navegação. NEVER Fluent API / `OnModelCreating` (padrão atual).
- Construtor vazio (EF) + construtor com parâmetros (Service), quando já for o padrão do arquivo.
- `DbSet<T>` novo MUST ser registrado em `GesContext`.
- Enum `ProfileTypeEnum`: `Admin=1`, `Cashier=2`, `Kitchen=3`, `FrontDesk=4`.

## 10. DTOs

- MUST ficar em `src/<modulo>/dtos/<recurso>/` (ou `src/shared/dtos/<recurso>/` para recursos compartilhados). NEVER em outro lugar.
- Propriedades `{ get; set; }` em PascalCase (JSON sai camelCase).
- Filtros: tipos nullable (`bool?`, `long?`, `DateTime?`); comentar intervalos (`// data da compra maior ou igual que`).
- DTO de resposta: construtor vazio + construtor com parâmetros.
- Mudou DTO → atualizar a interface em `GesFrontEnd/src/app/share/models`.
- NEVER expor `PasswordHash` ou outro segredo em DTO de resposta.

## 11. Injeção de dependência (`Program.cs`)

Classe nova de Data/Service/Util MUST ter interface e registro `AddScoped<IX, X>()` no bloco certo (`// data`, `// service`, `// utils`).

- NEVER alterar `Program.cs` além do registro DI da tarefa.
- Ordem do pipeline (não mudar): Swagger (só Development) → `UseHttpsRedirection` → `UseCors("AllowAngular")` → `UseAuthentication` → `UseAuthorization` → `MapControllers`.
- CORS `AllowAngular`: somente `http://localhost:4200`.

## 12. Banco e migrations (alto risco — ASK)

- Mudança de schema MUST passar por migration: `dotnet ef migrations add <NomePascalCase>`.
- NEVER editar `Migrations/` à mão (inclui `*.Designer.cs` e `GesContextModelSnapshot.cs`).
- NEVER rodar `dotnet ef database update` nem SQL destrutivo (`drop`, `truncate`, `delete` sem `where`) sem autorização.
- Datas MUST ser UTC: `DateTime.UtcNow`. Filtro de data vindo da query string: `DateTime.SpecifyKind(valor, DateTimeKind.Utc)`.
- Dados fixos de teste (`ProfileTypes`, `Meals`) vivem em `databaseHelper.md`; se mudar, atualizar o arquivo.

## 13. Autenticação e segurança (alto risco — ASK)

| Item | Valor |
|---|---|
| Access token | JWT HS256, 1 h, claims `id` e `profileTypeId` |
| Refresh token | 64 bytes aleatórios em Base64, 3 dias, rotativo (usou → deleta → emite outro) |
| Senha | `ICryptData.EncryptPass` / `VerifyPass` (BCrypt, cost 12) |
| Config | `Jwt:Key` (≥ 32 caracteres), `Jwt:Issuer`, `Jwt:Audience`, `ConnectionStrings:DefaultConnection` |

- Login falho: mensagem genérica (`"CPF OU SENHA INVALIDOS"`). NEVER revelar se errou CPF ou senha.
- NEVER guardar, logar ou devolver senha/hash.
- `appsettings.json` real NÃO é versionado. Config nova → atualizar `appsettings.Example.json`.
- NEVER commitar CPF/telefone reais; usar fictícios de `json/`.

Regras de negócio (validar no **Service**):
1. Perfis só são cadastrados pelo Admin; Admins só pelo Dev.
2. Admin acessa todas as funções.
3. Usuário tem um único perfil.
4. Todo ingresso tem comprador com nome e telefone.
5. Baixa de ingresso só **uma vez**.
6. Ingresso é comprado separadamente do produto.
7. Relatório só no fim do evento e só Admin.
8. Almoço presencial: 1 por pessoa; marmita sem limite.
9. Comprador pode ter `LeadBuyerId` (auto-relacionamento em `Buyers`).

## 14. Pendências conhecidas — NÃO corrigir, apenas avisar

As pendências de `DESENV_RULES.md` (seção 3) continuam valendo. Adicionais encontradas no código:

**Namespaces e nomes**
1. `UserAuthController` está em `gesApi.src.Controller` (singular); os demais em `GesApi.src.Controllers`.
2. `BuyerReqRes` fica em `feijoada/dtos/buyer/` mas declara `namespace GesApi.src.DTOs.Employee`.
3. `TicketReq`, `TicketRes` e DTOs de `User` declaram `gesApi.src.DTOs`; `TicketFilters` usa `GesApi.src.DTOs.Ticket`.
4. `UserAuthData` está em `gesApi.src.Data.DataInterfaces` (plural); as outras classes Data em `GesApi.src.Data`.
5. `ITicketsData` (plural) vs `ITicketService` (singular).
6. `DeleteTicket` (Service) vs `DeleteTicketById` (Data).
7. Namespaces de DTO coincidem com nomes de entidade (`DTOs.Buyer`, `DTOs.Ticket`, `DTOs.Meal`, `DTOs.Employee`): risco de ambiguidade de tipo.
8. Typos: `AcessToken` (contrato da API; não renomear sem alinhar com o frontend), `FirtsMigration` (migration; não editar).

**Estilo**
9. `Boolean` e `bool` misturados.
10. `Nullable` desabilitado, mas `BuyerFilter` usa `#nullable enable`.
11. `using` sem uso (ex.: `System.Security.Cryptography.Xml` em `BuyerService`, `Microsoft.AspNetCore.Mvc.TagHelpers` em `Program.cs`).
12. Exceções customizadas usam chave de `namespace` em linha própria.
13. `Meal` não tem construtor; `Buyer`, `Ticket`, `Employee` têm.
14. `EmployeesController` e `MealsController` não têm o `// [Authorize]` comentado que existe em `BuyersController` e `TicketsController`.
15. `bool res` atribuído e não usado nos `Delete...` dos controllers.

**Comportamento**
16. `TicketData.DeleteTicketById` usa `SaveChanges()` síncrono em método `async`.
17. `CryptData` e `AuthenticateUser` têm métodos `async` sem `await` (warning CS1998).
18. `UserRes.Id` nunca é preenchido (o frontend recebe `0`).
19. `UpdateBuyerById` recebe `BuyerFilter` como corpo (reaproveita DTO de filtro).
20. CORS sem credenciais habilitadas (relevante quando o cookie `refreshCookie` for realmente usado).

## 15. Checklist de pronto

- [ ] `dotnet build` sem erros e sem warnings novos
- [ ] Camadas respeitadas; interface + DI registradas em `Program.cs`
- [ ] Service devolve DTO (`TransformToResponse`), nunca entidade
- [ ] Exceções mapeadas para o status correto (§6); "não encontrado" lança `KeyNotFoundException`
- [ ] Todo método de escrita chama `SaveChangesAsync`
- [ ] Datas em UTC; filtros de data com `SpecifyKind(..., Utc)`
- [ ] Migration criada se o modelo mudou (e **não aplicada**)
- [ ] DTO novo em `src/<modulo>/dtos/<recurso>/` (ou `src/shared/dtos/<recurso>/`) + interface espelho no frontend (`share/models`)
- [ ] `docs/backend.md`, `json/` e `appsettings.Example.json` atualizados quando aplicável
- [ ] Nada fora do escopo alterado; nenhum pacote novo; sem apagar arquivos/pastas/branches e sem commit/push/PR sem autorização