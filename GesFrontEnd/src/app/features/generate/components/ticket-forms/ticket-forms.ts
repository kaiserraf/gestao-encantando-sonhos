import { Component, OnInit, computed, inject, model, signal } from '@angular/core';
import { TicketTable } from '../ticket-table/ticket-table';
import { MealService } from '../../../../core/services/meal.service';
import { Meal } from '../../../../share/models/meal.model';
import { Ticket } from '../../../../share/models/ticket.model';

const CURRENCY_FORMATTER = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

@Component({
  imports: [TicketTable],
  selector: 'app-ticket-forms',
  styleUrl: './ticket-forms.css',
  templateUrl: './ticket-forms.html',
})
export class TicketForms implements OnInit {
  private readonly mealService = inject(MealService);

  /** Lista de ingressos sincronizada com o componente pai e com a tabela. */
  tickets = model<Ticket[]>([]);
  isLoading = signal<boolean>(false);
  loadError = signal<string | null>(null);

  /** Cálculo em centavos (inteiros) para evitar imprecisão de ponto flutuante. */
  readonly totalCents = computed(() =>
    this.tickets().reduce((acc, ticket) => {
      const priceCents = Math.round((ticket.price ?? 0) * 100);
      return acc + priceCents * ticket.quantity;
    }, 0)
  );

  readonly totalValue = computed(() => this.totalCents() / 100);

  readonly formattedTotal = computed(() =>
    CURRENCY_FORMATTER.format(this.totalValue())
  );

  ngOnInit(): void {
    if (this.tickets().length === 0) {
      this.loadMeals();
    }
  }

  loadMeals(): void {
    this.isLoading.set(true);
    this.loadError.set(null);

    this.mealService.getMeals().subscribe({
      next: (meals: Meal[]) => {
        const mappedTickets: Ticket[] = meals.map((meal) => ({
          mealId: meal.id,
          name: meal.mealName,
          price: meal.price,
          quantity: 0,
        }));
        this.tickets.set(mappedTickets);
        this.isLoading.set(false);
      },
      error: () => {
        this.loadError.set('Não foi possível carregar os valores das marmitas.');
        this.isLoading.set(false);
      },
    });
  }
}
