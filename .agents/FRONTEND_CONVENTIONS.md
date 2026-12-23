# FRONTEND_CONVENTIONS.md — GesFrontEnd (para agentes de IA)

Escopo: `GesFrontEnd/`. Complementa `AGENTS.md`, `.agents/DESENV_RULES.md` e `docs/frontend.md`.
Precedência em conflito: `DESENV_RULES.md` > este arquivo > código vizinho.
Termos: **MUST** = obrigatório · **NEVER** = proibido · **ASK** = pedir confirmação antes.

## 0. Fluxo obrigatório

1. Ler `DESENV_RULES.md` e `docs/frontend.md`.
2. Abrir um componente/serviço vizinho parecido e **copiar a estrutura**.
3. Alterar somente o escopo pedido. Problema fora do escopo: **avisar, não corrigir** (ver §15).
4. Ao final: rodar `npm run build`, atualizar `docs/frontend.md` se rota/serviço/model/componente mudou, informar arquivos alterados.

## 1. Stack (fixa)

- Angular `^22.2.0`, standalone, Signals, control flow novo. TypeScript `~6.0.2`.
- Ícones: `@lucide/angular`. Estilo: CSS puro, um arquivo por componente. Testes: Vitest.
- Prettier: `printWidth: 100`, `singleQuote: true`. npm.
- NEVER adicionar dependência sem autorização.

## 2. Idioma

| O quê | Idioma |
|---|---|
| Identificadores, nomes de arquivo | Inglês |
| Texto de UI, mensagens de erro/sucesso | pt-BR |
| Comentários, JSDoc | pt-BR |

## 3. Estrutura de pastas

```
src/app/
├── core/{config,interceptors,layout/<nome>,services}
├── features/<feature>/{pages/<page>,components/<component>}
└── share/{components/<component>,models}
```

- Pasta compartilhada se chama `share` (NEVER `shared`).
- Cada componente = pasta própria com `<nome>.ts`, `<nome>.html`, `<nome>.css` (sem sufixo `.component`).
- Page = componente roteado; só compõe `<app-sidebar>` + componente(s) da feature. Sem lógica.
- Lógica/UI da funcionalidade → `features/<feature>/components/`.
- `share/components/` somente se usado por mais de uma feature.
- Serviço HTTP → `core/services/`. Interface/type → `share/models/` (NEVER em outro lugar).

## 4. Nomenclatura

| Elemento | Regra | Exemplo |
|---|---|---|
| Arquivo de componente | kebab-case | `buyer-forms.ts` |
| Classe de componente | PascalCase, **sem** `Component` | `BuyerForms` |
| Selector | `app-` + kebab-case | `app-ticket-status` |
| Serviço | `<recurso>.service.ts` / `XxxService` | `meal.service.ts` |
| Model | `<recurso>.model.ts` | `ticket.model.ts` |
| Interceptor / config | `<nome>.interceptor.ts` / `<nome>.config.ts` | `auth.interceptor.ts` |
| Signal, método, propriedade | camelCase | `isLoading`, `loadError` |
| Constante de módulo | UPPER_SNAKE_CASE | `MAX_ITEMS_PER_PAGE` |
| Classe CSS | kebab-case | `table-state` |

Sufixos de model: `...Response` (retorno da API), `Create...Dto` (corpo de criação), `...ListItem` (linha de tabela com nomes resolvidos), sem sufixo (modelo de UI).

## 5. Componentes

Esqueleto:

```ts
@Component({
  imports: [],                    // standalone é default: NEVER `standalone: true`
  selector: 'app-exemplo',
  styleUrl: './exemplo.css',      // singular
  templateUrl: './exemplo.html',  // NEVER template/style inline
})
export class Exemplo implements OnInit {
  private readonly exemploService = inject(ExemploService); // DI só com inject()
  items = signal<Item[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);
  total = computed(() => this.items().length);
  ngOnInit(): void { this.load(); }
}
```

MUST:
- `inject()` para DI; serviços `private readonly`. NEVER injeção por construtor.
- Estado em `signal()`, derivado em `computed()`. Alterar só com `.set()` / `.update()`.
- Atualização de lista imutável (`map`, `filter`, spread).
- Pai ↔ filho: `model<T>()` (two-way, `[(x)]`) ou `input<T>()`. NEVER `@Input()` em código novo.
- Tipo de retorno explícito nos métodos.
- Handler DOM recebe `Event` + cast: `(event.target as HTMLInputElement).value`.
- Page vazia: `export class Home {}`.
- Reutilizar antes de criar (ver §13).

### 5.1 Carregamento de dados

Todo componente que busca dados MUST ter `isLoading`, `loadError` e o signal de dados:

```ts
load(): void {
  this.isLoading.set(true);
  this.loadError.set(null);
  this.service.get().subscribe({
    next: (data) => { this.items.set(data); this.isLoading.set(false); },
    error: () => { this.loadError.set('Não foi possível carregar ...'); this.isLoading.set(false); },
  });
}
```

- Requisição secundária (só resolver nomes): `forkJoin` + `catchError(() => of([] as T[]))`.
- Id não resolvido → fallback `#<id>`.
- Formulário: `isSubmitting` + `finalize(() => isSubmitting.set(false))` + `errorMessage`/`successMessage`; começar `onSubmit()` com `if (this.isSubmitting()) return;`.
- Erro HTTP: extrair `err?.error` (string) ou `err?.error?.message` ou `err?.message`, com fallback fixo em pt-BR. NEVER exibir stack trace.

### 5.2 Paginação (cliente)

```ts
const MAX_ITEMS_PER_PAGE = 20;
currentPage = signal<number>(1);
totalPages = computed(() => Math.max(1, Math.ceil(this.items().length / MAX_ITEMS_PER_PAGE)));
visibleItems = computed(() => {
  const start = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
  return this.items().slice(start, start + MAX_ITEMS_PER_PAGE);
});
```

`nextPage()` / `previousPage()` com guarda de limite; ao recarregar: `currentPage.set(1)`.

## 6. Templates

- MUST usar `@if` / `@else if` / `@else` / `@for` / `@empty`. NEVER `*ngIf` / `*ngFor`.
- `@for` MUST ter `track` por id estável.
- Signals lidos com parênteses: `{{ isLoading() }}`.
- Ordem de estados: `@if (isLoading()) … @else if (loadError()) … @else { @for … @empty … }`.
- Linha de estado em tabela: `<td colspan="N" class="table-state">` (+ `table-error` em erro).
- Erro de formulário: `role="alert"` + `form-error`. Sucesso: `role="status"` + `form-success`.
- `<button>` nativo MUST ter `type`.
- Elemento raiz com classe do componente (`<div class="buyer-list-table">`).
- Valor ausente: `-`.
- Indentação: `.html` com 4 espaços, `.ts` com 2 (manter o padrão do arquivo editado).

## 7. Serviços HTTP

```ts
@Injectable({ providedIn: 'root' })
export class MealService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Meals`; // igual ao nome do controller no backend
  getMeals(): Observable<Meal[]> { return this.http.get<Meal[]>(this.baseUrl); }
}
```

- 1 serviço por recurso da API; `providedIn: 'root'`.
- URL MUST usar `API_BASE_URL` (`core/config/api.config.ts`). NEVER URL fixa em serviço/componente.
- Retorno `Observable<T>` tipado com `share/models`. NEVER `any`.
- Nomes: `get<X>()`, `get<X>ById(id)`, `post<X>()` / `create<X>()`, `create<X>Batch()`.
- Serviço NEVER faz `subscribe`; o componente faz.
- NEVER setar `Authorization` manualmente: o `authInterceptor` injeta `Bearer` lendo `access_token` (ou `token`) do `localStorage`.
- Model MUST espelhar o DTO do backend (`GesApi/src/<modulo>/dtos` ou `GesApi/src/shared/dtos`). Backend mudou DTO → atualizar o model.

## 8. Models (`share/models/`)

- `export interface` (ou `export type` para uniões). NEVER em outro lugar.
- Todo model novo MUST ser re-exportado em `share/models/index.ts`.
- Campos em camelCase, espelhando o JSON. Opcional `?`, nulo `| null`. Datas = `string` ISO.
- Estados fixos: união de string (`TicketStatusType = 'Pago' | 'Usado' | 'Cancelado' | 'Reservado'`).
- Mapa por união: `Record<UniãoDeStrings, ...>` (exige cobrir todos os casos).

## 9. Rotas (`app.routes.ts`)

- MUST usar `loadComponent` (lazy) apontando para **page**:
  ```ts
  { path: 'buyers', loadComponent: () => import('./features/lists/pages/list-buyers/list-buyers').then((m) => m.ListBuyers) }
  ```
- Rotas atuais: `''`, `newTicketSale`, `buyers`, `tickets`.
- Rotas de nova venda MUST seguir o padrão `new[Objeto]Sale` (ex.: `newTicketSale`, `newProductSale`) — NEVER usar um nome genérico como `newSale`.
- Rota nova: adicionar em `app.routes.ts`, no menu da `Sidebar` e em `docs/frontend.md`.

## 10. Formatação de dados

- Moeda: `Intl.NumberFormat('pt-BR', { style: 'currency', currency: 'BRL' })` como constante de módulo (NEVER instanciar dentro de método).
- Cálculo monetário em centavos inteiros: `Math.round((price ?? 0) * 100)`.
- Data: `Intl.DateTimeFormat('pt-BR', { dateStyle: 'short', timeStyle: 'short' })`; vazia/inválida → `'-'`.
- Placeholder de preço ausente: `R$XX,XX`.

## 11. CSS

- Estilo por componente (`styleUrl`). `src/styles.css` só global (fonte, reset do `body`, links).
- Fonte: `'Fira Sans', sans-serif`.
- Definir `:host { display: ... }` em todo componente.
- Budget de build: CSS de componente com warning em 4 kB e erro em 8 kB. Estourou → dividir o componente.
- Componente reutilizável tematizável: CSS variables com fallback (`var(--btn-bg, #0e4288)`).
- Usar SOMENTE a paleta abaixo; cor nova exige autorização.

| Cor | Uso |
|---|---|
| `#0e4288` | Azul principal (botão, título, texto de card) |
| `#0a3269` | Hover do botão |
| `#1a4a8a` | Título da sidebar |
| `#8abfff` | Fundo da sidebar |
| `#eaf3ff` | Texto claro na sidebar |
| `#edf6ff` | Fundo de card/formulário |
| `#dee7f3` | Bordas/divisores |
| `#c1cbd5` | Borda de checkbox/input |
| `#ffffff` / `#1a1a1a` | Fundo / texto globais |

Status de ingresso (badge): `Pago` → `status-green` (`#d7f5e3` / `#146c43`) · `Usado` → `status-gray` (`#e4e9f0` / `#4a5568`) · `Cancelado` → `status-red` (`#fde2e2` / `#b42318`) · `Reservado` → `status-yellow` (`#fef3c7` / `#92400e`).

Padrão visual: raio `10px` (botão), `20px` (card/sidebar); sombra `rgba(14, 66, 136, 0.08)`; título de card em maiúsculas.

## 12. Ícones (Lucide)

Importar no componente que usa e aplicar como atributo de `<svg>` com a classe `lucide-icon`:

```ts
@Component({ imports: [LucideHome], /* ... */ })
```
```html
<svg lucideHome class="lucide-icon"></svg>
```

## 13. Componentes compartilhados (reutilizar antes de criar)

| Componente | Selector | API |
|---|---|---|
| `Buttons` | `app-buttons` | `label`, `disabled`, `type` (`'button' \| 'submit'`) |
| `NameInput` | `app-name-input` | `[(value)]` string |
| `PhoneInput` | `app-phone-input` | `[(value)]` string |
| `BuyerDropdown` | `app-buyer-dropdown` | `[(value)]` `number \| null`; `[options]` opcional (se ausente, carrega via `EmployeeService`) |
| `Sidebar` (`core/layout`) | `app-sidebar` | sem inputs; vai no `<header>` de toda page |
| `TicketStatus` (`lists`) | `app-ticket-status` | `[status]` `TicketStatusType` |

Estrutura de page:

```html
<header>
    <app-sidebar></app-sidebar>
</header>

<app-componente-da-feature></app-componente-da-feature>
```

## 14. Segurança

- Token só é lido do `localStorage` no `authInterceptor` (com guarda `typeof localStorage !== 'undefined'`).
- NEVER logar/exibir/versionar token, CPF ou telefone reais; usar dados fictícios.
- Perfis (`ProfileTypes`): 1 Admin, 2 Cashier, 3 Kitchen, 4 FrontDesk. Tela nova MUST considerar qual perfil acessa.
- Regra de negócio crítica é validada no **backend**; o frontend só reflete (ex.: botão "Baixa" desabilitado quando `status === 'Usado'`).
- ASK antes de mexer em autenticação/autorização.

## 15. Checklist de pronto

- [ ] `npm run build` sem erros e sem warnings novos (inclui budget de CSS)
- [ ] Prettier aplicado
- [ ] Componente com `.ts` + `.html` + `.css`, no lugar certo (feature vs `share`)
- [ ] `inject()`, signals, control flow novo com `track`
- [ ] Estados loading / erro / vazio tratados, mensagens em pt-BR
- [ ] Model novo em `share/models/` + `index.ts`
- [ ] Serviço novo em `core/services/` com `API_BASE_URL`
- [ ] Rota nova lazy + item na Sidebar
- [ ] `docs/frontend.md` atualizado
- [ ] Nada fora do escopo alterado; nenhuma dependência nova; sem commit/push sem autorizaçãos