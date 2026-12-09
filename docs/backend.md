# Documentação Backend Gestão Encantando Sonhos - Feijoada
Sistema de gestão de feijoadas. Este documento contempla apenas o backend do projeto (`GesApi`), incluindo arquitetura, configuração, modelo de dados, autenticação, padrão de respostas e todas as rotas HTTP da API.

## 1. Visão Geral
O backend é uma API REST construída com **.NET 10** (`net10.0`), usando **ASP.NET Core** e **Entity Framework Core** com banco de dados **PostgreSQL**, autenticação baseada em **JWT + Refresh Token** com rotação, política de CORS configurada para o frontend Angular (`http://localhost:4200`) e documentação interativa via **Swagger** em ambiente de desenvolvimento.

### 1.1. Stack e dependências
| Dependência | Versão | Uso |
|---|---|---|
| ASP.NET Core (.NET 10) | `net10.0` | Servidor HTTP, roteamento, CORS e injeção de dependências |
| `Microsoft.EntityFrameworkCore` | `10.0.13` | ORM e gerenciamento do banco de dados |
| `Microsoft.EntityFrameworkCore.Design` | `10.0.13` | Geração e gerenciamento de migrations |
| `Npgsql.EntityFrameworkCore.PostgreSQL` | `10.0.3` | Provedor EF Core para PostgreSQL |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | `10.0.13` | Emissão e validação de access tokens JWT |
| `BCrypt.Net-Next` | `4.2.0` | Hash e verificação segura de senhas |
| `Swashbuckle.AspNetCore` | `10.3.0` | Geração da interface Swagger / SwaggerUI |
| `Microsoft.AspNetCore.OpenApi` | `10.0.12` | Suporte OpenAPI no ASP.NET Core |

### 1.2. Estrutura de pastas
O código-fonte em `GesApi/src/` é organizado em módulos de domínio (`feijoada`, `estoque`, `financeiro`) e uma área transversal (`shared`), com todas as pastas em minúsculo e mantendo a separação interna por camadas (`controllers`, `services`, `data`, `dtos`):

```text
GesApi/
├── GesApi.csproj
├── GesApi.http
├── appsettings.json
├── appsettings.Development.json
├── appsettings.Example.json
├── Properties/
│   └── launchSettings.json
├── Migrations/
├── json/
└── src/
    ├── Program.cs
    ├── feijoada/
    │   ├── controllers/
    │   ├── data/
    │   │   └── datainterface/
    │   ├── dtos/
    │   │   ├── buyer/
    │   │   ├── meal/
    │   │   └── ticket/
    │   └── services/
    │       └── servicesinterface/
    ├── estoque/
    │   ├── controllers/
    │   ├── data/
    │   ├── dtos/
    │   └── services/
    ├── financeiro/
    │   ├── controllers/
    │   ├── data/
    │   ├── dtos/
    │   └── services/
    └── shared/
        ├── config/
        ├── controllers/
        ├── data/
        │   ├── datainterface/
        │   └── modelsefcore/
        ├── dtos/
        │   ├── employee/
        │   └── user/
        ├── services/
        │   └── servicesinterface/
        └── utils/
            ├── exceptions/
            └── utilsinterfaces/
```

### 1.3. Configuração
As configurações de conexão e JWT ficam em `appsettings.json` (modelo em `appsettings.Example.json`):
- `ConnectionStrings:DefaultConnection`: string de conexão PostgreSQL (`Host`, `Port`, `Database`, `Username`, `Password`).
- `Jwt:Key`: chave simétrica (mínimo 32 caracteres) usada na assinatura HMAC-SHA256.
- `Jwt:Issuer`: emissor do token.
- `Jwt:Audience`: público-alvo do token.
- **CORS**: política `AllowAngular` permitindo requisições de `http://localhost:4200` com qualquer cabeçalho e método HTTP.

## 2. Modelo de dados (PostgreSQL)
Todos os dados são criados a partir de migrations geradas pelo EF Core (`GesContext`), garantindo compatibilidade entre o código e o banco de dados. As tabelas são:

### Buyers (`Buyer`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `bigint` | Not Null, Primary Key (Identity) |
| `Name` | `text` | - |
| `Phone` | `text` | - |
| `EmployeeId` | `bigint` | Not Null, FK -> `Employees` (Cascade) |
| `LeadBuyerId` | `bigint` | Null, FK -> `Buyers` |

### ProfileTypes (`ProfileTypes`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `integer` (`ProfileTypeEnum`) | Not Null, Primary Key |
| `FunctionName` | `text` | - |

Valores do enum `ProfileTypeEnum`:
| Valor | Nome |
|---|---|
| `1` | `Admin` |
| `2` | `Cashier` |
| `3` | `Kitchen` |
| `4` | `FrontDesk` |

### Employees (`Employee`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `bigint` | Not Null, Primary Key (Identity) |
| `Name` | `text` | - |
| `Phone` | `text` | - |
| `Cpf` | `text` | Verificado como único na camada de serviço no cadastro |
| `PasswordHash` | `text` | Hash BCrypt |
| `RegisterDate` | `timestamp with time zone` | Not Null (UTC) |
| `ProfileTypeId` | `integer` (`ProfileTypeEnum`) | Not Null, FK -> `ProfileTypes` (Cascade) |

### Tickets (`Ticket`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `bigint` | Not Null, Primary Key (Identity) |
| `BuyDate` | `timestamp with time zone` | Not Null (UTC) |
| `Cleared` | `boolean` | Not Null |
| `ClearedDate` | `timestamp with time zone` | Null (UTC) |
| `MealId` | `integer` | Not Null, FK -> `Meals` (Cascade) |
| `BuyerId` | `bigint` | Not Null, FK -> `Buyers` (Cascade) |

### Meals (`Meal`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `integer` | Not Null, Primary Key (Identity) |
| `MealName` | `text` | - |
| `Items` | `text[]` | Array de itens da refeição |
| `Price` | `numeric` | Not Null |

### RefreshTokens (`RefreshTokens`)
| Campo | Tipo (PostgreSQL) | Restrições |
|---|---|---|
| `Id` | `integer` | Not Null, Primary Key (Identity) |
| `Token` | `text` | Token aleatório em Base64 |
| `EmployeeId` | `bigint` | Not Null, FK -> `Employees` (Cascade) |
| `CreatedDate` | `timestamp with time zone` | Not Null (UTC) |
| `ExpiresAt` | `timestamp with time zone` | Not Null (UTC) |

## 3. Padrão de Resposta

### 3.1. UserAuth

#### 3.1.1 Register (`POST /UserAuth/Register`)
| Método | Status | Body |
|---|---|---|
| `POST` | 201 | `UserRes` com `Name` e `ProfileTypeId` do usuário registrado |
| `POST` | 400 | `CpfExistsException`: `"O CPF JÁ ESTÁ CADASTRADO"` |
| `POST` | 500 | `DbUpdateException`: erro ao persistir dados no banco |

#### 3.1.2 Login (`POST /UserAuth/Login`)
| Método | Status | Body |
|---|---|---|
| `POST` | 200 | `UserRes` com `Name`, `ProfileTypeId`, `AcessToken` e `RefreshToken` |
| `POST` | 400 | `IncorrectException`: `"CPF OU SENHA INVALIDOS"` |
| `POST` | 500 | `OperationCanceledException`: erro na operação com o banco de dados |

#### 3.1.3 Logout (`POST /UserAuth/Logout`)
| Método | Status | Body |
|---|---|---|
| `POST` | 200 | `bool` indicando se o refresh token foi removido do banco |
| `POST` | 401 | Cookie `refreshCookie` ausente, token JWT inválido ou `RefreshTokenNotFindException` |

#### 3.1.4 RefreshToken (`POST /UserAuth/RefreshToken`)
| Método | Status | Body |
|---|---|---|
| `POST` | 200 | `UserRes` com `Name`, `ProfileTypeId`, novo `AcessToken` e novo `RefreshToken` |
| `POST` | 401 | Cookie `refreshCookie` ausente, `RefreshTokenNotFindException` ou `InvalidRefreshTokenException` |

---

### 3.2. Tickets

#### 3.2.1 Create (`POST /Tickets`)
| Método | Status | Body |
|---|---|---|
| `POST` | 201 | `TicketRes` do ingresso criado |
| `POST` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.2.2 Create Batch (`POST /Tickets/batch`)
| Método | Status | Body |
|---|---|---|
| `POST` | 201 | `List<TicketRes>` com todos os ingressos criados em uma única transação no banco |
| `POST` | 400 | `"A lista de ingressos não pode estar vazia."` (quando a lista enviada é nula ou vazia) |
| `POST` | 500 | `DbUpdateException` ou `OperationCanceledException` (com rollback da transação) |

#### 3.2.3 Read All (`GET /Tickets`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<TicketRes>` com todos os ingressos |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.2.4 Read By Id (`GET /Tickets/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `TicketRes` do ingresso solicitado |
| `GET` | 404 | `KeyNotFoundException`: ingresso não encontrado |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.2.5 Read By Filter (`GET /Tickets/Filter`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<TicketRes>` com os ingressos filtrados, ordenados por `BuyDate` decrescente |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.2.6 Cleared By Id (`POST /Tickets/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `POST` | 200 | `bool` (`true`) após dar baixa no ingresso (`Cleared = true` e `ClearedDate = DateTime.UtcNow`) |
| `POST` | 404 | `KeyNotFoundException`: ingresso não encontrado |
| `POST` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.2.7 Delete (`DELETE /Tickets/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `DELETE` | 200 | `"DELETED"` |
| `DELETE` | 404 | `KeyNotFoundException`: `"ESSE TICKET NÃO EXISTE"` |
| `DELETE` | 500 | `DbUpdateException` ou `OperationCanceledException` |

---

### 3.3. Buyers

#### 3.3.1 Create (`POST /Buyers`)
| Método | Status | Body |
|---|---|---|
| `POST` | 201 | `BuyerReqRes` do comprador criado (incluindo o `Id` gerado) |
| `POST` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.3.2 Read All (`GET /Buyers`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<BuyerReqRes>` com todos os compradores (incluindo `Id`) |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.3.3 Read By Id (`GET /Buyers/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `BuyerReqRes` do comprador solicitado |
| `GET` | 404 | `KeyNotFoundException`: comprador não encontrado |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.3.4 Read By Filter (`GET /Buyers/Filter`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<BuyerReqRes>` com os compradores filtrados |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.3.5 Update By Id (`POST /Buyers/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `POST` | 200 | `BuyerReqRes` com os dados atualizados do comprador |
| `POST` | 404 | `KeyNotFoundException`: comprador não encontrado |
| `POST` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.3.6 Delete By Id (`DELETE /Buyers/{id:long}`)
| Método | Status | Body |
|---|---|---|
| `DELETE` | 200 | `"DELETED"` |
| `DELETE` | 404 | `KeyNotFoundException`: comprador não encontrado |
| `DELETE` | 500 | `DbUpdateException` ou `OperationCanceledException` |

---

### 3.4. Employees

#### 3.4.1 Read All (`GET /Employees`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<EmployeeRes>` com `Id` e `Name` de todos os funcionários, ordenado por `Name` |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

---

### 3.5. Meals

#### 3.5.1 Read All (`GET /Meals`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `List<MealRes>` com `Id`, `MealName`, `Items` e `Price` de todas as refeições, ordenado por `Id` |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

#### 3.5.2 Read By Id (`GET /Meals/{id:int}`)
| Método | Status | Body |
|---|---|---|
| `GET` | 200 | `MealRes` da refeição solicitada |
| `GET` | 404 | `KeyNotFoundException`: `"REFEIÇÃO NÃO ENCONTRADA"` |
| `GET` | 500 | `DbUpdateException` ou `OperationCanceledException` |

## 4. Autenticação
A API utiliza **JWT Bearer** para autenticação stateless de requisições protegidas e **Refresh Tokens** persistidos no PostgreSQL com rotação:

- **Hash de senha**: realizado com `BCrypt.Net-Next` no cadastro e verificado no login.
- **Access Token (JWT)**:
  - Assinado com `HMAC-SHA256` utilizando `Jwt:Key`, validando `Issuer`, `Audience`, `Lifetime` e `IssuerSigningKey`.
  - Claims incluídas: `id` (ID do funcionário) e `profileTypeId` (`ProfileTypeEnum`).
  - Validade: **1 hora** (`DateTime.UtcNow.AddHours(1)`).
  - Deve ser enviado no cabeçalho `Authorization: Bearer <token>`.
- **Refresh Token e Rotação**:
  - Gerado com 64 bytes criptograficamente aleatórios codificados em Base64 e armazenado na tabela `RefreshTokens` com validade de **3 dias**.
  - Nas rotas `POST /UserAuth/RefreshToken` e `POST /UserAuth/Logout`, o token é lido a partir do cookie HTTP `refreshCookie`.
  - Ao renovar (`POST /UserAuth/RefreshToken`), o refresh token anterior é removido do banco (rotação), a expiração é validada e um novo par de `AcessToken` e `RefreshToken` é emitido.
- **Proteção de rotas (`[Authorize]`)**: (RETIRADO PARA TESTES)
  - **Protegidas**: todas as rotas de `TicketsController`, `BuyersController` e `POST /UserAuth/Logout`.
  - **Públicas**: `POST /UserAuth/Register`, `POST /UserAuth/Login`, `POST /UserAuth/RefreshToken`, `EmployeesController` e `MealsController`.

## 5. Rotas HTTP

### 5.1. UserAuth (`/UserAuth`)
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| `POST` | `/UserAuth/Register` | Pública | Cadastra um novo funcionário (`LoginRegisterReq`) |
| `POST` | `/UserAuth/Login` | Pública | Autentica CPF e senha (`LoginUserReq`), retornando `AcessToken` e `RefreshToken` |
| `POST` | `/UserAuth/Logout` | JWT + Cookie `refreshCookie` | Invalida o refresh token no banco, encerrando a sessão |
| `POST` | `/UserAuth/RefreshToken` | Cookie `refreshCookie` | Rotaciona o refresh token e emite um novo `AcessToken` |

### 5.2. Tickets (`/Tickets`)
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| `POST` | `/Tickets` | JWT | Gera um novo ingresso (`TicketReq`: `Cleared`, `MealId`, `BuyerId`) |
| `POST` | `/Tickets/batch` | JWT | Gera múltiplos ingressos em lote em uma única transação (`List<TicketReq>`) |
| `GET` | `/Tickets` | JWT | Lista todos os ingressos disponíveis |
| `GET` | `/Tickets/{id:long}` | JWT | Busca um ingresso pelo seu `Id` |
| `GET` | `/Tickets/Filter` | JWT | Filtra ingressos via query string (`Cleared`, `MealId`, `BuyerId`, `BuyDateStart`, `BuyDateEnd`) |
| `POST` | `/Tickets/{id:long}` | JWT | Dá baixa em um ingresso pelo seu `Id` (body: `bool`) |
| `DELETE` | `/Tickets/{id:long}` | JWT | Deleta um ingresso pelo seu `Id` |

### 5.3. Buyers (`/Buyers`)
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| `POST` | `/Buyers` | JWT | Cadastra um novo comprador (`BuyerReqRes`: `Name`, `Phone`, `EmployeeId`, `LeadBuyerId?`) |
| `GET` | `/Buyers` | JWT | Lista todos os compradores disponíveis (retornando `Id`, `Name`, `Phone`, `EmployeeId`, `LeadBuyerId`) |
| `GET` | `/Buyers/{id:long}` | JWT | Busca um comprador pelo seu `Id` |
| `GET` | `/Buyers/Filter` | JWT | Filtra compradores via query string (`Name`, `Phone`, `EmployeeId`, `LeadBuyerId`) |
| `POST` | `/Buyers/{id:long}` | JWT | Atualiza as informações de um comprador pelo seu `Id` (body: `BuyerFilter`) |
| `DELETE` | `/Buyers/{id:long}` | JWT | Deleta um comprador pelo seu `Id` |

### 5.4. Employees (`/Employees`)
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| `GET` | `/Employees` | Pública | Lista todos os funcionários (`Id` e `Name`), ordenados por nome |

### 5.5. Meals (`/Meals`)
| Método | Rota | Auth | Descrição |
|---|---|---|---|
| `GET` | `/Meals` | Pública | Lista todas as refeições (`Id`, `MealName`, `Items`, `Price`), ordenadas por `Id` |
| `GET` | `/Meals/{id:int}` | Pública | Busca uma refeição pelo seu `Id` |
