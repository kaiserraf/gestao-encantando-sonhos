# Documentação Frontend Gestão Encantando Sonhos - Feijoada

Sistema de gestão de feijoadas. Este documento contempla apenas o frontend do projeto, incluindo arquitetura, rotas, serviços, modelos, componentes e padrão visual.

## 1. Visão Geral

- **Framework:** Angular `^22.2.0` (standalone components, Signals, `model()`, `computed()`, `inject()`).
- **Ícones:** `@lucide/angular` (`^1.76.0`).
- **Estilização:** CSS por componente + estilos globais em `src/styles.css` com fonte `Fira Sans` (Google Fonts), fundo `#ffffff` e texto `#1a1a1a`.
- **Testes:** Vitest (`^5.0.0`) com `jsdom`.
- **API Base:** definida por ambiente em `src/environments/` e exposta via `API_BASE_URL` em `src/app/core/config/api.config.ts`.

---

## 2. Estrutura de Pastas (`GesFrontEnd/src/app`)

```
src/app/
├── app.config.ts               # Providers globais (Router, HttpClient + authInterceptor)
├── app.routes.ts               # Rotas lazy-loaded da aplicação
├── app.ts / app.html / app.css # Componente raiz (<router-outlet>)
├── core/
│   ├── config/                 # URL base da API
│   ├── interceptors/           # authInterceptor (Bearer token via localStorage)
│   ├── layout/sidebar/         # Componente de navegação lateral (Sidebar)
│   └── services/               # Serviços HTTP (Buyers, Categories, Donations, Employees, Meals, Products, Tickets)
├── features/
│   ├── home/pages/home/        # Página inicial
│   ├── generate/               # Fluxo de cadastro de comprador, geração de ingressos, produtos e doações
│   │   ├── pages/new-ticket-buyer/
│   │   ├── pages/new-product/
│   │   ├── pages/new-donation/
│   │   └── components/         # create, buyer-forms, donation-create, product-create, ticket-forms, ticket-table
│   └── lists/                  # Listagens de compradores, ingressos, produtos e doações
│       ├── pages/list-buyers/
│       ├── pages/list-donations/
│       ├── pages/list-products/
│       └── components/         # list-table.css (estilo compartilhado), buyer-list-table, donation-list-table, product-list-table, ticket-list-modal, ticket-list-table, ticket-status
└── share/
    ├── components/             # buttons, buyer-dropdown, name-input, phone-input
    ├── models/                 # Interfaces TypeScript e barrel index.ts
    └── utils/                  # Utilitários compartilhados (conversion-factor.utils, currency.utils, phone.utils)
```

---

## 3. Rotas (`app.routes.ts`)

Todas as rotas utilizam carregamento sob demanda (`loadComponent`):

| Caminho | Página | Descrição |
|---|---|---|
| `/` | `Home` | Página inicial com `Sidebar` |
| `/newTicketSale` | `NewTicketBuyer` | Cadastro de comprador e geração de ingressos |
| `/newProduct` | `NewProduct` | Página de cadastro de novo produto |
| `/newDonation` | `NewDonation` | Página de cadastro de nova doação |
| `/buyers` | `ListBuyers` | Listagem de compradores |

---

## 4. Camada Core (`core/`)

### 4.1 Configuração e Autenticação
- `API_BASE_URL` (`core/config/api.config.ts`): lê `environment.apiBaseUrl` (`src/environments/`).
- `authInterceptor` (`core/interceptors/auth.interceptor.ts`): intercepta requisições HTTP e injeta o header `Authorization: Bearer <token>` caso exista `access_token` ou `token` no `localStorage`.

### 4.2 Serviços HTTP (`core/services/`)

| Serviço | Endpoint Base | Métodos |
|---|---|---|
| `BuyerService` (`buyer.service.ts`) | `/Buyers` | `postBuyers(buyer)`, `postBuyersBatch(buyers)`, `getBuyers()`, `getBuyersById(id)` |
| `CategoryService` (`category.service.ts`) | `/Categories` | `getCategories()` |
| `DonationService` (`donation.service.ts`) | `/Donation` | `createDonation(donation)` |
| `EmployeeService` | `/Employees` | `getEmployees()` |
| `MealService` | `/Meals` | `getMeals()`, `getMealById(id)` |
| `ProductService` (`product.service.ts`) | `/inventory` | `getProducts()`, `createProduct(product)` |
| `TicketService` | `/Tickets` | `createTicket(ticket)`, `createTicketsBatch(tickets)`, `getTickets()`, `getTicketsByBuyerId(buyerId)`, `clearedTicket(id)`, `clearedTicketsByBuyer(buyerId)` |

---

## 5. Modelos (`share/models/`)

Exportados via `share/models/index.ts`:

- **`Buyer` / `BuyerResponse` / `BuyerListItem`** (`buyer.model.ts`):
  - `id?: number` (`number` em `BuyerResponse`), `name: string`, `phone: string`, `employeeId: number`, `leadBuyerId?: number | null`.
  - `BuyerListItem`: `id: number`, `name: string`, `phone: string`, `employeeName: string`, `leadBuyerId: number | null`, `leadBuyerName: string | null`.
- **`Employee` / `EmployeeOption`** (`employee.model.ts`):
  - `id: number`, `name: string`.
- **`Meal`** (`meal.model.ts`):
  - `id: number`, `mealName: string`, `items: string[]`, `price: number`.
- **`Ticket`** (`ticket.model.ts`, modelo de UI):
  - `mealId: number`, `name: string`, `price?: number | null`, `quantity: number`.
- **`CreateTicketDto`** (`ticket.model.ts`):
  - `cleared: boolean`, `mealId: number`, `buyerId: number`.
- **`TicketResponse`** (`ticket.model.ts`):
  - `id: number`, `buyDate: string`, `cleared: boolean`, `clearedDate?: string | null`, `mealId: number`, `buyerId: number`.
- **`TicketStatusType` / `TicketListItem`** (`ticket.model.ts`):
  - `TicketStatusType`: `'Pago' | 'Usado' | 'Cancelado' | 'Reservado'`.
  - `TicketListItem`: `id: number`, `mealName: string`, `buyDate: string`, `status: TicketStatusType`, `clearedDate: string | null`.
- **`Category`** (`category.model.ts`):
  - `id: number`, `name: string`.
- **`ProductDisplayUnit` / `CreateProductDto` / `ProductResponse`** (`product.model.ts`):
  - `ProductDisplayUnit`: `'kg' | 'g' | 'ml' | 'L' | 'UN'`.
  - `CreateProductDto`: `name: string`, `categories: string[]`, `unitType: string`, `unitExibe: ProductDisplayUnit`, `conversionFactor: number`, `saleValue: number`.
  - `ProductResponse`: `id: number`, `name: string`, `unitType: string`, `quantity: number`, `saleValue: number`.
- **`CreateDonationDto` / `DonationResponse`** (`donation.model.ts`):
  - `CreateDonationDto`: `productId: number`, `quantityAdded: number`, `buyValue: number`, `origin: string`.
  - `DonationResponse`: `id: number`, `productId: number`, `quantityAdded: number`, `donationDate: string`.

---

## 6. Features e Componentes

### 6.1 `generate` (`/newTicketSale`, `/newProduct`, `/newDonation`)
- **`NewTicketBuyer`**: página que reúne `Sidebar` e `Create`.
- **`NewProduct`**: página de cadastro de produto com `Sidebar` e `ProductCreate`.
- **`ProductCreate`**: formulário de cadastro de produto (`name`, `selectedCategories` carregadas via `CategoryService` com chips removíveis, `unitType`, `unitExibe`, `conversionFactor` no formato `000000,0` e `saleValue` em `BRL`) com envio para `ProductService.createProduct()`.
- **`NewDonation`**: página de cadastro de doação com `Sidebar` e `DonationCreate`.
- **`DonationCreate`**: formulário de cadastro de doação (`productId` carregado via `ProductService.getProducts()`, `quantityAdded` inteiro, `buyValue` opcional em `BRL` com tooltip explicativo e `origin`) com envio para `DonationService.createDonation()`.
- **`Create`**: orquestra o formulário de comprador (`buyerName`, `buyerPhone`, `employeeId`), checkbox opcional para cadastrar dependentes (`createDependentsCheckBox`, `dependentNames`), checkbox opcional para gerar ingressos (`createTicketCheckBox`) e envio para `BuyerService` (`postBuyers` e `postBuyersBatch` com `leadBuyerId` herdando telefone e funcionário do comprador pai) + `TicketService` (`createTicketsBatch`).
- **`BuyerForms`**: agrupa `NameInput`, `PhoneInput`, `BuyerDropdown` e o cadastro opcional de dependentes (checkbox `Cadastrar Dependentes`, campos dinâmicos de nome, botão `Novo Dependente` e remoção de dependentes extras) usando `model()` para two-way binding com `Create`.
- **`TicketForms`**: carrega as refeições via `MealService.getMeals()`, inicializa os itens de `Ticket` e calcula o total em centavos (`totalCents`, `totalValue`, `formattedTotal` em `pt-BR`/`BRL`).
- **`TicketTable`**: exibe a tabela de ingressos com incremento/decremento imutável de `quantity` por `mealId` e placeholder `R$XX,XX` quando não há preço.

### 6.2 `lists` (`/buyers`, `/products`, `/donations`)
- **`list-table.css`**: folha de estilo única compartilhada via `styleUrl: '../list-table.css'` por todas as tabelas de listagem (`BuyerListTable`, `DonationListTable`, `ProductListTable` e `TicketListTable`), definindo cabeçalho com fundo azul (`#edf6ff`), itens com fundo branco (`#ffffff`) e paginação padronizada.
- **`ListBuyers`**: página de compradores com `Sidebar` e `BuyerListTable`.
- **`BuyerListTable`**: exibe a listagem de compradores carregada de `BuyerService` e `EmployeeService` (nome, telefone, vendedor, comprador líder e coluna `Info` com botão `Ingressos`), com abertura da modal `TicketListModal` e estados de carregamento, vazio e erro.
- **`TicketListModal`**: modal exibida sobre a listagem de compradores com o título, nome do comprador, botão `Baixa em todos os ingressos` no topo e a tabela `TicketListTable` filtrada pelo comprador pai (`leadBuyerId`) quando existir, ou pelo próprio comprador (`id`).
- **`TicketListTable`**: exibe a listagem de ingressos do comprador selecionado carregada de `TicketService.getTicketsByBuyerId()` e `MealService` (tipo marmita, data da compra, status, data da baixa e opções), com suporte a baixa individual e em lote, além de estados de carregamento, vazio e erro.
- **`TicketStatus`**: badge visual para os status (`Pago`, `Usado`, `Cancelado`, `Reservado`) e cores associadas (`status-green`, `status-gray`, `status-red`, `status-yellow`).

### 6.3 Componentes Compartilhados (`share/components/` e `core/layout/`)
- `Sidebar` (`core/layout/sidebar`): menu lateral de navegação.
- `Buttons` (`share/components/buttons`): botão reutilizável.
- `BuyerDropdown` (`share/components/buyer-dropdown`): seleção de vendedor/funcionário.
- `NameInput` (`share/components/name-input`): campo de nome com `label` configurável (padrão `'Nome'`).
- `PhoneInput` (`share/components/phone-input`): campo de telefone com formatação `(XX) X XXXX-XXXX` e limite de 11 dígitos.