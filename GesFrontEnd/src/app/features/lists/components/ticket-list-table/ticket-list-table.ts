import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { catchError, forkJoin, of } from 'rxjs';
import { BuyerService } from '../../../../core/services/buyerConnection';
import { MealService } from '../../../../core/services/meal.service';
import { TicketService } from '../../../../core/services/ticket.service';
import { BuyerResponse } from '../../../../share/models/BuyersModel';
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
  styleUrl: './ticket-list-table.css',
  templateUrl: './ticket-list-table.html',
})
export class TicketListTable implements OnInit {
  private readonly ticketService = inject(TicketService);
  private readonly buyerService = inject(BuyerService);
  private readonly mealService = inject(MealService);

  tickets = signal<TicketListItem[]>([]);
  currentPage = signal<number>(1);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);
  errorMessage = signal<string | null>(null);

  totalPages = computed(() =>
    Math.max(1, Math.ceil(this.tickets().length / MAX_ITEMS_PER_PAGE))
  );

  visibleTickets = computed(() => {
    const startIndex = (this.currentPage() - 1) * MAX_ITEMS_PER_PAGE;
    return this.tickets().slice(startIndex, startIndex + MAX_ITEMS_PER_PAGE);
  });

  ngOnInit(): void {
    this.loadTickets();
  }

  clearedTicket(ticket: TicketListItem): void{
    this.errorMessage.set(null);

    if(ticket.clearedDate != null || ticket.status === 'Usado'){
      this.errorMessage.set('O ticket já foi dado baixa!');
      return;
    }

    this.ticketService.clearedTicket(ticket.id).subscribe({
      next: () => {
        const clearedDate = new Date().toISOString();
        this.tickets.update((items) =>
          items.map((item) =>
            item.id === ticket.id
              ? { ...item, status: 'Usado', clearedDate }
              : item
          )
        );
      },
      error: () => {
        this.errorMessage.set('Não foi possível dar baixa no ticket.');
      },
    });
  }

  /** Carrega os ingressos e resolve nomes de compradores e refeições. */
  loadTickets(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    forkJoin({
      tickets: this.ticketService.getTickets(),
      buyers: this.buyerService.getBuyers().pipe(catchError(() => of([] as BuyerResponse[]))),
      meals: this.mealService.getMeals().pipe(catchError(() => of([] as Meal[]))),
    }).subscribe({
      next: ({ tickets, buyers, meals }) => {
        const buyerMap = new Map<number, string>(buyers.map((buyer) => [buyer.id, buyer.name]));
        const mealMap = new Map<number, string>(meals.map((meal) => [meal.id, meal.mealName]));

        const mappedTickets: TicketListItem[] = tickets.map((ticket: TicketResponse) => ({
          id: ticket.id,
          buyerName: buyerMap.get(ticket.buyerId) ?? `#${ticket.buyerId}`,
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
