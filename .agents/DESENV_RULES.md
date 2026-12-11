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

## 2. Convenções específicas (Backend e Frontend)
Antes de implementar ou alterar qualquer funcionalidade, consulte o guia correspondente:
- **Backend (`GesApi/`)**: leia [`BACKEND_CONVENTIONS.md`](BACKEND_CONVENTIONS.md) — contém arquitetura modular em camadas (`benefitLunch`, `inventory`, `finance`, `shared`), estilo C#, tratamento de erros, banco de dados e migrations, segurança/autenticação, regras de negócio, localização de DTOs (`src/<modulo>/dtos/<recurso>/`), restrições e checklist de pronto.
- **Frontend (`GesFrontEnd/`)**: leia [`FRONTEND_CONVENTIONS.md`](FRONTEND_CONVENTIONS.md) — contém estrutura de pastas, nomenclatura, padrões de componentes/signals, templates, serviços HTTP, localização de models (`src/app/share/models/`), CSS, segurança e checklist de pronto.

Sempre que houver comunicação entre API e Angular, os DTOs do backend e as interfaces em `GesFrontEnd/src/app/share/models` devem permanecer espelhados.

## 3. Pendências conhecidas (avisar, NÃO corrigir sem eu pedir)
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