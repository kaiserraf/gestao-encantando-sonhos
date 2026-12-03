# FRONTEND_CONVENTIONS.md — GesFrontEnd

Convenções do frontend do GES (Gestão Encantando Sonhos), extraídas do código existente em `GesFrontEnd/`.
Complementa `.agents/DESENV_RULES.md` e `docs/frontend.md`. Em caso de conflito, `DESENV_RULES.md` vence.

> Regra de ouro: **siga o padrão dos arquivos vizinhos**. Se algo não estiver aqui, olhe um componente/serviço parecido e copie a estrutura.

---

## 1. Stack

| Item | Valor |
|---|---|
| Framework | Angular `^22.2.0` (standalone, Signals, control flow novo) |
| Linguagem | TypeScript `~6.0.2` (`target: ES2022`) |
| Ícones | `@lucide/angular` |
| Estado | Signals (`signal`, `computed`, `model`, `input`) + RxJS só para HTTP |
| Estilo | CSS puro, **um arquivo por componente** + `src/styles.css` global |
| Formatação | Prettier (`printWidth: 100`, `singleQuote: true`, parser `angular` para `.html`) |
| Gerenciador | npm (`npm@11.19.0`) |

Comandos: `npm start` (dev), `npm run build`, `npm test`.

**Não adicionar dependências sem autorização** (ver `AGENTS.md`).

---

## 2. Idioma

| O quê | Idioma |
|---|---|
| Identificadores (classes, métodos, variáveis, arquivos, rotas de código) | **Inglês** |
| Textos exibidos ao usuário (labels, mensagens de erro/sucesso, placeholders) | **Português (pt-BR)** |
| Comentários e JSDoc | **Português (pt-BR)** |

---

## 3. Estrutura de pastas

```
src/app/
├── app.config.ts / app.routes.ts / app.ts / app.html / app.css
├── core/                          # Infra usada pelo app inteiro
│   ├── config/                    # api.config.ts (API_BASE_URL)
│   ├── interceptors/              # authInterceptor
│   ├── layout/<nome>/             # Sidebar (componente de layout)
│   └── services/                  # Serviços HTTP, 1 por recurso da API
├── features/<feature>/            # 1 pasta por funcionalidade (home, generate, lists)
│   ├── pages/<page>/              # Componente de página (ligado a uma rota)
│   └── components/<component>/    # Componentes usados só dentro da feature
└── share/                         # Reutilizável entre features (atenção: "share", não "shared")
    ├── components/<component>/
    └── models/                    # Interfaces TypeScript + index.ts (barrel)
```

Regras:

- **Page** = componente roteado. Só compõe layout (`<app-sidebar>`) + componente(s) da feature. Sem lógica pesada.
- **Component de feature** = lógica e UI da funcionalidade. Fica em `features/<feature>/components/`.
- Só vai para `share/components/` o que for usado por **mais de uma feature** (ou claramente genérico: botão, inputs).
- Serviço HTTP sempre em `core/services/`. Model/interface sempre em `share/models/`.
- Cada componente tem **3 arquivos na própria pasta**: `.ts`, `.html`, `.css` (sem `.component` no nome).

---

## 4. Nomenclatura

### 4.1 Arquivos e pastas

- Componentes: `kebab-case`, sem sufixo `.component` → `buyer-forms/buyer-forms.ts`.
- Serviços: `<recurso>.service.ts` → `meal.service.ts`, `ticket.service.ts`, `employee.service.ts`.
- Models: `<recurso>.model.ts` → `meal.model.ts`, `ticket.model.ts`, `employee.model.ts`.
- Interceptors: `<nome>.interceptor.ts`.
- Config: `<nome>.config.ts`.

### 4.2 Código

| Elemento | Padrão | Exemplo |
|---|---|---|
| Classe de componente | `PascalCase`, **sem** sufixo `Component` | `BuyerForms`, `TicketListTable` |
| Selector | prefixo `app-` + kebab-case | `app-ticket-status` |
| Classe de serviço | `PascalCase` + `Service` | `MealService` |
| Interface / type | `PascalCase` | `TicketResponse`, `TicketStatusType` |
| Signals / propriedades / métodos | `camelCase` | `isLoading`, `loadError`, `visibleBuyers` |
| Constantes de módulo | `UPPER_SNAKE_CASE` | `MAX_ITEMS_PER_PAGE`, `API_BASE_URL` |
| Classes CSS | `kebab-case` | `table-state`, `status-green` |

### 4.3 Sufixos de model (seguir o padrão do backend)

| Sufixo | Uso | Exemplo |
|---|---|---|
| `...Response` | Formato que a API devolve | `TicketResponse`, `BuyerResponse` |
| `Create...Dto` | Corpo enviado para criar | `CreateTicketDto` |
| `...ListItem` | Linha já "resolvida" para tabela (nomes no lugar de ids) | `BuyerListItem`, `TicketListItem` |
| sem sufixo | Modelo de UI | `Ticket`, `Meal`, `Employee` |

---

## 5. Componentes

### 5.1 Esqueleto padrão

```ts
import { Component, OnInit, computed, inject, signal } from '@angular/core';

@Component({
  imports: [],                         // standalone é o padrão: NÃO usar `standalone: true`
  selector: 'app-exemplo',             // sempre prefixo app-
  styleUrl: './exemplo.css',           // singular (styleUrl), arquivo separado
  templateUrl: './exemplo.html',       // template sempre em arquivo separado (sem inline)
})
export class Exemplo implements OnInit {
  // 1) Dependências via inject() — nunca via construtor
  private readonly exemploService = inject(ExemploService);

  // 2) Estado como signals, com tipo explícito
  items = signal<Item[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  // 3) Estado derivado com computed()
  total = computed(() => this.items().length);

  // 4) Ciclo de vida
  ngOnInit(): void {
    this.loadItems();
  }

  // 5) Métodos públicos usados pelo template e privados auxiliares (privados por último)
  loadItems(): void { /* ... */ }
}
```

### 5.2 Regras

- **Standalone sempre**; dependências do template vão em `imports: []` (use `imports: []` vazio quando não há).
- **Injeção** com `inject()`; serviços como `private readonly`.
- **Estado** com `signal()`; **nunca** mutar o valor direto — use `.set()` / `.update()`.
- **Atualização de listas é imutável** (`map`, `filter`, spread):
  ```ts
  this.tickets.update((list) =>
    list.map((item) => (item.mealId === ticket.mealId ? { ...item, quantity: item.quantity + 1 } : item))
  );
  ```
- **Comunicação pai ↔ filho**:
  - Two-way → `model<T>()` no filho e `[(prop)]="signalDoPai"` no pai.
  - Somente entrada → `input<T>()`.
  - Não use o decorator `@Input()`; use `input()`.
- **Dropdowns/inputs compartilhados** expõem o valor como `value = model<T>()`.
- Use `ngOnInit` (`implements OnInit`) para carregar dados iniciais.
- Tipos de retorno explícitos nos métodos (`: void`, `: string`, ...).
- Handlers de evento DOM recebem `Event` e fazem cast: `(event.target as HTMLInputElement).value`.
- Componentes de página exportam classe vazia: `export class Home {}`.

### 5.3 Padrão de carregamento de dados (listas e dropdowns)

Todo componente que busca dados expõe **três estados** e os trata no template:

```ts
isLoading = signal<boolean>(false);
loadError = signal<string | null>(null);
// + o signal com os dados

load(): void {
  this.isLoading.set(true);   // 1) liga loading
  this.loadError.set(null);   // 2) limpa erro anterior

  this.service.get().subscribe({
    next: (data) => { this.items.set(data); this.isLoading.set(false); },
    error: () => {
      this.loadError.set('Não foi possível carregar os ...'); // msg amigável em pt-BR
      this.isLoading.set(false);
    },
  });
}
```

- Requisição principal falha → mostra `loadError`.
- Requisições **secundárias** (só para resolver nomes) usam `catchError(() => of([] as T[]))` dentro de um `forkJoin`, para não derrubar a tela.
- Quando um id não é resolvido, mostrar fallback `#<id>` (ex.: `#12`).
- Para submissão de formulário: `isSubmitting` signal + `finalize(() => isSubmitting.set(false))` + `errorMessage` / `successMessage`.
- Evitar duplo envio: `if (this.isSubmitting()) return;` no início do `onSubmit()`.

### 5.4 Listas com paginação

Padrão usado em `BuyerListTable` e `TicketListTable`:

```ts
const MAX_ITEMS_PER_PAGE = 20;               // constante de módulo

currentPage = signal<number>(1);
totalPages = computed(() => Math.max(1, Math.ceil(this.items().length / MAX_ITEMS_PER_PAGE)));
visibleItems = computed(() => {
  const start = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
  return this.items().slice(start, start + MAX_ITEMS_PER_PAGE);
});
// nextPage() / previousPage() com guarda de limites; ao recarregar: currentPage.set(1)
```

Paginação é **no cliente** (a API devolve tudo).

---

## 6. Templates (HTML)

- Usar o **control flow novo**: `@if`, `@else if`, `@else`, `@for`, `@empty`. **Não** usar `*ngIf` / `*ngFor`.
- `@for` **sempre** com `track` por id estável: `@for (ticket of tickets(); track ticket.mealId)`.
- Signals são lidos **com parênteses** no template: `{{ isLoading() }}`.
- Ordem dos estados em tabela: `@if (isLoading()) … @else if (loadError()) … @else { @for … @empty … }`.
  Linhas de estado usam `<td colspan="N" class="table-state">` (+ `table-error` em erro).
- Mensagens de formulário: `role="alert"` em erro (`form-error`) e `role="status"` em sucesso (`form-success`).
- Botões nativos: sempre `type="button"` (ou `submit` quando for o caso).
- Classes CSS em `kebab-case`; elemento raiz do template tem uma classe com o nome do componente (`<div class="buyer-list-table">`).
- Texto vazio/ausente em tabela: `-` (`{{ valor ?? '-' }}`).
- Indentação dos `.html`: **4 espaços** (definida em `.editorconfig`; os `.ts` usam 2). Mantenha o padrão do arquivo que está editando.

---

## 7. Serviços HTTP (`core/services/`)

```ts
@Injectable({ providedIn: 'root' })
export class MealService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Meals`;   // rota do controller (PascalCase, igual ao backend)

  getMeals(): Observable<Meal[]> {
    return this.http.get<Meal[]>(this.baseUrl);
  }

  getMealById(id: number): Observable<Meal> {
    return this.http.get<Meal>(`${this.baseUrl}/${id}`);
  }
}
```

- 1 serviço por recurso da API, `providedIn: 'root'`.
- URL base sempre via `API_BASE_URL` (`core/config/api.config.ts`, alimentada por `environment.apiBaseUrl` em `src/environments/`). **Nunca** escrever URL fixa no serviço/componente.
- Métodos retornam `Observable<T>` **tipado** com as interfaces de `share/models`. Nada de `any`.
- Nomes de métodos: `get<Recurso>()`, `get<Recurso>ById(id)`, `post<Recurso>()` / `create<Recurso>()`, `createXxxBatch()`.
- O serviço **não** faz `subscribe`; quem consome (componente) faz.
- Autenticação: o `authInterceptor` injeta `Authorization: Bearer <token>` lendo `access_token` (ou `token`) do `localStorage`. Não setar header manualmente nos serviços.
- Respostas e DTOs devem espelhar os DTOs do backend (`GesApi/src/DTOs`). Ao mudar um DTO no backend, atualize o model correspondente.

### Tratamento de erro HTTP no componente

```ts
error: (err) => {
  // Backend pode devolver string pura ou objeto { message }
  const detail =
    typeof err?.error === 'string'
      ? err.error
      : err?.error?.message || err?.message || 'Erro ao enviar dados para o servidor.';
  this.errorMessage.set(`Falha ao cadastrar: ${detail}`);
},
```

Nunca exibir stack trace; mensagens sempre em português.

---

## 8. Models (`share/models/`)

- Sempre `export interface` (ou `export type` para uniões), **nunca** em outro lugar (regra do `DESENV_RULES.md`, seção 8).
- Todo model novo deve ser re-exportado em `share/models/index.ts`:
  ```ts
  export * from './meal.model';
  ```
- Campos espelham o JSON da API em `camelCase`. Opcional com `?`, nulo com `| null`.
- Datas vêm da API como `string` ISO (`buyDate: string`).
- Documente campos com JSDoc em pt-BR quando o significado não for óbvio (ver `Ticket`).
- Uniões de string para estados fixos: `export type TicketStatusType = 'Pago' | 'Usado' | 'Cancelado' | 'Reservado';`
- Mapas de apoio usam `Record<UniãoDeStrings, ...>` para forçar cobertura de todos os casos (ver `STATUS_CLASS_MAP` em `ticket-status.ts`).

---

## 9. Rotas (`app.routes.ts`)

- **Lazy loading** com `loadComponent` em todas as rotas:
  ```ts
  {
    path: 'buyers',
    loadComponent: () =>
      import('./features/lists/pages/list-buyers/list-buyers').then((m) => m.ListBuyers),
  },
  ```
- Rotas apontam sempre para **pages** (nunca para componentes internos).
- Rotas atuais: `''` (Home), `newSale`, `buyers`, `tickets`.
- Ao criar rota nova: adicionar em `app.routes.ts`, no menu da `Sidebar` e em `docs/frontend.md`.

---

## 10. Formatação de dados (pt-BR)

- **Moeda**: reutilize `CURRENCY_FORMATTER` de `share/utils/currency.utils.ts` (`Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })`).
- **Cálculo de dinheiro em centavos (inteiros)** para evitar erro de ponto flutuante:
  ```ts
  const priceCents = Math.round((ticket.price ?? 0) * 100);
  ```
- **Datas**: `Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' })`. Se vazia ou inválida, retornar `'-'`.
- Placeholder de valor ausente: `R$XX,XX`.

---

## 11. Estilos (CSS)

- **CSS por componente** (`styleUrl`). `src/styles.css` só tem o global: fonte, reset do `body`, links sem sublinhado.
- Fonte: `'Fira Sans', sans-serif` (importada no `styles.css`; repetida no componente quando ele precisa).
- Componentes customizados são `inline` por padrão → defina `:host { display: block | flex | inline-block; }`.
- Classes em `kebab-case`; evite seletor de tag solto, exceto dentro do escopo do componente (`button`, `table`).
- Comentários CSS em pt-BR explicando o "porquê".
- **Budget de build**: CSS de componente com aviso em 4 kB e erro em 8 kB. Se estourar, quebre em componentes menores.
- Componente reutilizável customizável por **CSS variables com fallback** (ver `Buttons`):
  ```css
  background-color: var(--btn-bg, #0e4288);
  border-radius: var(--btn-radius, 10px);
  ```

### Paleta em uso

| Cor | Uso |
|---|---|
| `#0e4288` | Azul principal (botões, títulos, texto de card) |
| `#0a3269` | Hover do botão |
| `#1a4a8a` | Azul escuro (títulos da sidebar) |
| `#8abfff` | Fundo da sidebar |
| `#eaf3ff` | Texto claro sobre a sidebar |
| `#edf6ff` | Fundo de card/formulário |
| `#dee7f3` | Bordas/divisores |
| `#c1cbd5` | Borda de checkbox/inputs |
| `#ffffff` / `#1a1a1a` | Fundo / texto globais |

Status de ingresso (badge pill):

| Status | Classe | Fundo | Texto |
|---|---|---|---|
| Pago | `status-green` | `#d7f5e3` | `#146c43` |
| Usado | `status-gray` | `#e4e9f0` | `#4a5568` |
| Cancelado | `status-red` | `#fde2e2` | `#b42318` |
| Reservado | `status-yellow` | `#fef3c7` | `#92400e` |

Padrões visuais: cantos arredondados (`10px` botões, `20px` cards/sidebar), sombra suave azulada (`rgba(14, 66, 136, 0.08)`), título de card em maiúsculas.

---

## 12. Ícones (Lucide)

- Importar o ícone **no componente que usa**, no array `imports`, e usar como atributo em `<svg>`:
  ```ts
  import { LucideHome } from '@lucide/angular';
  @Component({ imports: [LucideHome], /* ... */ })
  ```
  ```html
  <svg lucideHome class="lucide-icon"></svg>
  ```
- Classe `lucide-icon` nos ícones; tamanho/cor definidos no CSS do componente.

---

## 13. Componentes compartilhados existentes (reutilize antes de criar)

| Componente | Selector | API |
|---|---|---|
| `Buttons` | `app-buttons` | `label`, `disabled`, `type` (`'button' \| 'submit'`) |
| `NameInput` | `app-name-input` | `[(value)]` string |
| `PhoneInput` | `app-phone-input` | `[(value)]` string |
| `BuyerDropdown` | `app-buyer-dropdown` | `[(value)]` `number \| null`, `[options]` opcional (se `null`, carrega via `EmployeeService`) |
| `Sidebar` (core/layout) | `app-sidebar` | sem inputs; incluir no `<header>` das pages |
| `TicketStatus` (lists) | `app-ticket-status` | `[status]` `TicketStatusType` |

Estrutura padrão de uma **page**:

```html
<header>
    <app-sidebar></app-sidebar>
</header>

<app-componente-da-feature></app-componente-da-feature>
```

---

## 14. Autenticação e segurança no frontend

- Token lido do `localStorage` (`access_token` ou `token`) **somente** no `authInterceptor`; protegido com `typeof localStorage !== 'undefined'`.
- Nunca logar, exibir ou versionar token, CPF ou telefone reais. Use dados fictícios.
- Perfis (`ProfileTypes`): **1 Admin, 2 Cashier, 3 Kitchen, 4 FrontDesk**. Ao criar telas novas, pense em qual perfil pode acessá-las (mesmo que o guard ainda não exista).
- Regras de negócio críticas (ex.: baixa de ingresso só uma vez) são validadas **no backend**; o frontend apenas reflete (ex.: botão "Baixa" desabilitado quando `status === 'Usado'`).

---

## 15. Definição de pronto (checklist frontend)

- [ ] `npm run build` compila sem erros nem warnings novos (inclui budgets de CSS)
- [ ] Código formatado com Prettier (`printWidth: 100`, aspas simples)
- [ ] Componente em `features/<feature>/` ou `share/components/` (conforme reuso), com `.ts` + `.html` + `.css`
- [ ] Dependências via `inject()`, estado via signals, control flow novo com `track`
- [ ] Estados de loading / erro / vazio tratados, com mensagens em pt-BR
- [ ] Models novos em `share/models/` e exportados no `index.ts`
- [ ] Serviço novo em `core/services/` usando `API_BASE_URL`
- [ ] Rota nova (se houver) lazy-loaded + item na Sidebar
- [ ] `docs/frontend.md` atualizado (rotas, serviços, modelos, componentes)
- [ ] Nada fora do escopo foi alterado; nenhuma dependência nova

---