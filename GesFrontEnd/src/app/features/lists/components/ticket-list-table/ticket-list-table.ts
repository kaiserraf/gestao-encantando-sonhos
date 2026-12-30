import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { catchError, finalize, forkJoin, of } from 'rxjs';
import { MealService } from '../../../../core/services/meal.service';
import { TicketService } from '../../../../core/services/ticket.service';
import { Meal } from '../../../../share/models/meal.model';
import { TicketListItem, TicketResponse } from '../../../../share/models/ticket.model';
import { TicketStatus } from '../ticket-status/ticket-status';
import { Buttons } from '../../../../share/components/buttons/buttons';

const MAX_ITEMS_PER_PAGE = 20;

const DATE_FORMATTER = new Intl.DateTimeFormat('pt-BR', {
  dateStyle: 'short',
  timeStyle: 'short',
});

@Component({
  imports: [TicketStatus, Buttons],
  selector: 'app-ticket-list-table',
  styleUrl: '../list-table.css',
  templateUrl: './ticket-list-table.html',
})
export class TicketListTable implements OnInit {
  private readonly ticketService = inject(TicketService);
  private readonly mealService = inject(MealService);

  buyerId = input.required<number>();

  tickets = signal<TicketListItem[]>([]);
  currentPage = signal<number>(1);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);
  errorMessage = signal<string | null>(null);
  isClearingAll = signal<boolean>(false);
  clearingTicketIds = signal<number[]>([]);

  hasPendingTickets = computed(() => this.tickets().some((ticket) => ticket.status !== 'Usado'));

  totalPages = computed(() => Math.max(1, Math.ceil(this.tickets().length / MAX_ITEMS_PER_PAGE)));

  visibleTickets = computed(() => {
    const startIndex = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
    return this.tickets().slice(startIndex, startIndex + MAX_ITEMS_PER_PAGE);
  });

  ngOnInit(): void {
    this.loadTickets();
  }

  /** Indica se a baixa individual deste ingresso está em andamento. */
  isClearingTicket(ticketId: number): boolean {
    return this.clearingTicketIds().includes(ticketId);
  }

  /** Realiza a baixa de um ingresso individualmente. */
  clearedTicket(ticket: TicketListItem): void {
    if (this.isClearingAll() || this.isClearingTicket(ticket.id)) {
      return;
    }

    this.errorMessage.set(null);

    if (ticket.clearedDate != null || ticket.status === 'Usado') {
      this.errorMessage.set('O ticket já foi dado baixa!');
      return;
    }

    this.clearingTicketIds.update((ids) => [...ids, ticket.id]);

    this.ticketService
      .clearedTicket(ticket.id)
      .pipe(
        finalize(() =>
          this.clearingTicketIds.update((ids) => ids.filter((id) => id !== ticket.id)),
        ),
      )
      .subscribe({
        next: (updatedTicket) => {
          this.tickets.update((items) =>
            items.map((item) =>
              item.id === ticket.id
                ? {
                    ...item,
                    status: updatedTicket.cleared ? 'Usado' : 'Pago',
                    clearedDate: updatedTicket.clearedDate ?? null,
                  }
                : item,
            ),
          );
        },
        error: (err) => {
          this.errorMessage.set(
            this.extractErrorMessage(err, 'Não foi possível dar baixa no ticket.'),
          );
        },
      });
  }

  /** Realiza a baixa em todos os ingressos pendentes do comprador selecionado. */
  clearAllTickets(): void {
    if (this.isClearingAll() || this.isLoading()) {
      return;
    }

    this.errorMessage.set(null);

    const pendingTickets = this.tickets().filter(
      (ticket) => ticket.clearedDate == null && ticket.status !== 'Usado',
    );

    if (pendingTickets.length === 0) {
      return;
    }

    this.isClearingAll.set(true);

    this.ticketService
      .clearedTicketsByBuyer(this.buyerId())
      .pipe(finalize(() => this.isClearingAll.set(false)))
      .subscribe({
        next: (updatedTickets) => {
          const updatedMap = new Map<number, TicketResponse>(
            updatedTickets.map((item) => [item.id, item]),
          );

          if (updatedMap.size > 0) {
            this.tickets.update((items) =>
              items.map((item) => {
                const updated = updatedMap.get(item.id);
                return updated
                  ? {
                      ...item,
                      status: updated.cleared ? 'Usado' : 'Pago',
                      clearedDate: updated.clearedDate ?? null,
                    }
                  : item;
              }),
            );
          }
        },
        error: (err) => {
          this.errorMessage.set(
            this.extractErrorMessage(err, 'Não foi possível dar baixa em todos os ingressos.'),
          );
        },
      });
  }

  /** Extrai a mensagem de erro HTTP retornada pela API, com fallback em pt-BR. */
  private extractErrorMessage(err: unknown, fallback: string): string {
    const httpError = err as { error?: unknown; message?: string } | null;
    if (typeof httpError?.error === 'string' && httpError.error.trim().length > 0) {
      return httpError.error;
    }
    const errorObj = httpError?.error as { message?: string } | null;
    if (typeof errorObj?.message === 'string' && errorObj.message.trim().length > 0) {
      return errorObj.message;
    }
    return fallback;
  }

  /** Carrega os ingressos do comprador e resolve nomes das refeições. */
  loadTickets(): void {
    this.isLoading.set(true);
    this.loadError.set(null);
    this.errorMessage.set(null);

    forkJoin({
      tickets: this.ticketService.getTicketsByBuyerId(this.buyerId()),
      meals: this.mealService.getMeals().pipe(catchError(() => of([] as Meal[]))),
    }).subscribe({
      next: ({ tickets, meals }) => {
        const mealMap = new Map<number, string>(meals.map((meal) => [meal.id, meal.mealName]));

        const mappedTickets: TicketListItem[] = tickets.map((ticket: TicketResponse) => ({
          id: ticket.id,
          mealName: mealMap.get(ticket.mealId) ?? `#${ticket.mealId}`,
          buyDate: ticket.buyDate,
          status: ticket.cleared ? 'Usado' : 'Pago',
          clearedDate: ticket.clearedDate ?? null,
        }));

        this.tickets.set(mappedTickets);
        this.currentPage.set(1);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os ingressos.');
        this.isLoading.set(false);
      },
    });
  }

  /** Avança para a próxima página respeitando o total de páginas. */
  nextPage(): void {
    if (this.currentPage() < this.totalPages()) {
      this.currentPage.update((page) => page + 1);
    }
  }

  /** Retorna para a página anterior quando disponível. */
  previousPage(): void {
    if (this.currentPage() > 1) {
      this.currentPage.update((page) => page - 1);
    }
  }

  /** Formata uma data ISO para pt-BR ou retorna '-' quando ausente/inválida. */
  formatDate(value: string | null | undefined): string {
    if (!value) {
      return '-';
    }

    const date = new Date(value);
    if (Number.isNaN(date.getTime())) {
      return '-';
    }

    return DATE_FORMATTER.format(date);
  }
}
