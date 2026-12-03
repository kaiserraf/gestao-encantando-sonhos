# DESENV_RULES.md — GES (Gestão Encantando Sonhos)

Regras para qualquer agente de IA que trabalhe neste repositório.
Leia este arquivo inteiro antes de alterar código.

## 0. Contexto
- Sistema web para gerir a Feijoada Encantando Sonhos (evento beneficente de uma ONG).
- Objetivo: centralizar ingressos, tirar a dependência de um único aparelho e melhorar a comunicação entre Recepção, Caixa e Cozinha.
- Stack **backend** (`GesApi/`): .NET + ASP.NET Core + EF Core + PostgreSQL (Npgsql), JWT + refresh token, BCrypt.
- Stack **frontend** (`GesFrontEnd/`): Angular v22, Lucide Icons
- Documentação viva: disponivel em `docs/`
- Para alterar/criar features no frontend, leia: `FRONTEND_CONVENTIONS.md`
- Para alterar/criar features no backend, leia: `BACKEND_CONVENTIONS.md`

## 1. Como se comportar
- Responda e comente em **português**. Identificadores de código em **inglês** (padrão do projeto).
- Seja direto e conciso: sem preâmbulo longo, sem enrolação.
- Execute a tarefa em silêncio e só responda quando terminar (resumo curto do que mudou).
- Se algo estiver ambíguo e o risco for alto (banco, auth, migrations), **pergunte antes**. Se for baixo, escolha o mais simples e diga a suposição.
- Não invente: se não achar um arquivo, classe ou rota, diga que não achou.
- Não refatore, renomeie ou "melhore" código fora do escopo pedido. Se achar um problema, **avise**, não corrija sozinho.

## 2. Arquitetura (sempre respeitar as camadas)
```
Controller  ->  Service  ->  Data  ->  GesContext (EF Core)
```
| Camada | Pasta | Responsabilidade |
|---|---|---|
| Controllers | `src/Controllers` | HTTP, binding, mapear exceção -> status code. **Sem regra de negócio.** |
| Services | `src/Services` (+ `ServicesInterface`) | Regra de negócio, montar entidade, converter para DTO de resposta |
| Data | `src/Data` (+ `DataInterface`) | Acesso ao banco via `GesContext`. **Sem regra de negócio.** |
| Models | `src/Data/ModelsEFCore` | Entidades EF Core |
| DTOs | `src/DTOs/<Dominio>` | `*Req`, `*Res`, `*Filter(s)` |
| Utils | `src/Utils` (+ `UtilsInterfaces`, `Exceptions`) | Cripto, JWT, exceções customizadas |
| Config | `src/Config` | `GesContext` |

Regras:
- Controller nunca acessa `GesContext` nem `IXxxData` diretamente.
- Service nunca retorna entidade EF; retorna DTO.
- Toda classe nova de Service/Data/Util tem **interface** e é registrada em `Program.cs` com `AddScoped`.
- Métodos assíncronos: `async Task<T>`, `await` sempre, sufixo `Async` **não** é usado neste projeto (siga o padrão existente).
- Entidades têm construtor vazio (EF) + construtor com parâmetros (uso no Service), quando já for o padrão do arquivo.

## 3. Convenções de código
- Chaves na **mesma linha** (`public class X {`), 4 espaços de indentação.
- Namespaces: siga o namespace dos arquivos vizinhos da mesma pasta. Hoje existem `gesApi.*` e `GesApi.*` misturados; **não renomeie namespaces sem eu pedir**.
- Rotas por `[Route("[controller]")]` + `[HttpXxx("...")]`, com `{id:long}` para ids `long`.
- Conversão entidade -> DTO: método `public static TransformToResponse(...)` dentro do Service.
- Filtros opcionais: propriedades `nullable` e `if (filtro.HasValue) query = query.Where(...)` no Data, com `AsNoTracking()` em leitura.
- Mensagens de erro ao usuário em português, MAIÚSCULAS quando seguir o padrão atual (ex.: `"CPF OU SENHA INVALIDOS"`).

## 4. Tratamento de erros (padrão do projeto)
Exceções customizadas ficam em `src/Utils/Exceptions`, com os 3 construtores padrão (vazio, `message`, `message + inner`).

| Exceção | Status |
|---|---|
| `CpfExistsException`, `IncorrectException` | 400 |
| `RefreshTokenNotFindException`, `InvalidRefreshTokenException` | 401 |
| `KeyNotFoundException` | 404 |
| `DbUpdateException`, `OperationCanceledException` | 500 |

- Quem **lança** a exceção de negócio é Service/Data; quem **converte em status** é o Controller (try/catch).
- Capturar do mais específico para o mais genérico.
- Nunca retornar stack trace ao cliente; `e.Message` apenas.
- Registro não encontrado em leitura/atualização/exclusão por id deve lançar `KeyNotFoundException` (-> 404).

## 5. Banco de dados e migrations
- Banco: PostgreSQL. Tudo que muda o schema passa por **migration do EF Core**.
- **Nunca** editar manualmente arquivos em `Migrations/` (incluindo `*.Designer.cs` e `GesContextModelSnapshot.cs`).
- Criar migration: `dotnet ef migrations add <NomeEmPascalCase> --project GesApi`.
- **Nunca** rodar `dotnet ef database update` nem comandos destrutivos (`drop`, `truncate`, `delete` sem `where`) sem eu pedir.
- Datas: sempre `DateTime.UtcNow`. Em filtros vindos da query string, use `DateTime.SpecifyKind(valor, DateTimeKind.Utc)` (Npgsql exige UTC em `timestamp with time zone`).
- Dados fixos de teste (`ProfileTypes`, `Meals`) ficam em `databaseHelper.md`. Se mudar, atualize o arquivo.

## 6. Segurança
- Senha: somente BCrypt via `ICryptData` (`EncryptPass` / `VerifyPass`). Nunca guardar, logar ou retornar senha/hash.
- Login falho: mensagem **genérica** (não revelar se foi CPF ou senha).
- JWT: claims atuais são `id` e `profileTypeId`. Access token 1h; refresh token 3 dias, **rotativo** (usa uma vez e é deletado).
- Segredos (`Jwt:Key`, connection string) ficam fora do git. `appsettings.json` real não é versionado; ao criar config nova, atualize `appsettings.Example.json`.
- Nunca commitar CPF, telefone ou dados reais de pessoas (usar os fakes de `json/`).
- Todo endpoint novo deve nascer pensando em autorização por perfil (seção 7), mesmo que o `[Authorize]` ainda não esteja ativo.

## 7. Regras de negócio (fonte: `doc01.md`)
Perfis (`ProfileTypes`): **1 Admin, 2 Cashier (Caixa), 3 Kitchen (Cozinha), 4 Front Desk (Recepção)**.

1. Perfis só são cadastrados pelo Admin; Admins só são cadastrados pelo Dev.
2. Admin tem acesso a todas as funções e gerencia os perfis.
3. Um usuário tem **um único** perfil.
4. Todo ingresso tem comprador identificado por **nome e telefone**.
5. Só é possível dar **baixa** em um ingresso **uma vez**.
6. Ingresso é comprado separadamente do produto; produtos consumidos são pagos no fechamento da conta.
7. Relatório só ao final do evento e só o Admin gera.
8. Almoço presencial: limite de **1 por pessoa**. Marmita: sem limite.
9. Comprador pode ter um `LeadBuyerId` (comprador líder, auto-relacionamento em `Buyers`).

Ao implementar algo que toque essas regras, valide no **Service**, não no Controller.

## 8. Models/DTOs
Tanto no frontend quanto no backend existem pastas de models, que ditam modelos que os dados devem seguir, ao haver comunicação entre a API e o Angular.

1. Ao gerar uma nova DTO no backend, ele deve ser sempre registrado como uma nova classe em `GesApi/src/DTOs`, seguindo o padrão de objetos que está na pasta (ex: DTOs para Buyers estarão na pasta `Buyers`), nunca se deve criar em outro lugar.
2. Ao criar uma nova Model no frontend, ela deve estar sempre registrada como uma export interface em `GesFrontEnd/src/app/share/models`, seguindo o mesmo padrão das outras interfaces que estão na pasta, nunca se deve criar em outro lugar.

## 9. Definição de pronto (checklist antes de responder)
- [ ] Compila (`dotnet build`) sem warnings novos
- [ ] Camadas respeitadas (seção 2) e interface + DI registradas
- [ ] Erros mapeados para o status correto (seção 4)
- [ ] Migration criada, se o modelo mudou (e **não** aplicada)
- [ ] `docs/backend.md` atualizado (tabelas, rotas, padrão de resposta)
- [ ] Exemplo em `json/` criado/atualizado para novos corpos de requisição
- [ ] `appsettings.Example.json` atualizado, se houve config nova
- [ ] Nada fora do escopo foi alterado

## 10. Pendências conhecidas (avisar, NÃO corrigir sem eu pedir)
Problemas já identificados no código atual:

1. `TicketService.ClearedTicketById` ignora o parâmetro `cleared` e sempre grava `true`; também não impede dar baixa duas vezes (regra 5).
2. `ReadTicketById` e `ReadBuyerById` não lançam `KeyNotFoundException` quando não acham o registro -> `NullReferenceException` (500) em vez de 404.
3. `BuyerData.UpdateBuyerById` não chama `SaveChangesAsync` (nada é persistido) e não trata id inexistente; a rota é `POST` no código e `PATCH` na documentação.
4. `UserAuthController` lê o refresh token do cookie `refreshCookie`, mas o Login/Refresh só devolvem o token no body (o cookie nunca é setado).
5. Nenhum controller usa `[Authorize]`; `Register` está aberto (regra 1 exige Admin). Tickets/Buyers sem controle por perfil.
6. `Cpf` e `Phone` de `Employee` estão documentados como `Unique`, mas não há índice único nas migrations. Também não há validação de formato de CPF.
7. `RegisterService` aceita qualquer `ProfileTypeId` (inclusive Admin) vindo do cliente.
8. Colunas ficaram `nullable` desde a `SegundaMigration` (`Name`, `Cpf`, `PasswordHash`...), divergindo do `docs/backend.md` ("Not Null").
9. `databaseHelper.md`: "marmita completa" no SQL custa `39.00`, mas a lista diz `R$39,90`.
10. `Logout` pode capturar `RefreshTokenNotFindException`, mas o Service nunca a lança (retorna `false`).
11. Rotas `/Filter` aparecem sem o prefixo do controller em `docs/backend.md` (deveria ser `/Tickets/Filter` e `/Buyers/Filter`).
12. `onDelete: Cascade` em `Employee -> ProfileTypes` e `Ticket -> Buyer/Meal`: excluir comprador/refeição apaga tickets.

## 11. Proibido sem autorização explícita
- Apagar arquivos, pastas ou branches.
- Rodar comandos que alterem o banco (`database update`, SQL destrutivo).
- Alterar `Program.cs` além do registro de DI/serviço necessário para a tarefa.
- Instalar/atualizar pacotes NuGet.
- Alterar arquivos em `Migrations/` manualmente.
- Commitar, dar push ou abrir PR.