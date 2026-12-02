import { Component, model } from '@angular/core';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { Ticket } from '../../../../share/models/ticket.model';

/** Texto exibido na coluna "Valor" quando nenhum valor é informado. */
export const TICKET_VALUE_PLACEHOLDER = 'R$XX,XX';

const CURRENCY_FORMATTER = new Intl.NumberFormat('pt-BR', {
  style: 'currency',
  currency: 'BRL',
});

@Component({
  imports: [Buttons],
  selector: 'app-ticket-table',
  styleUrl: './ticket-table.css',
  templateUrl: './ticket-table.html',
})
export class TicketTable {
  /** Ingressos exibidos na tabela (two-way signal model). */
  tickets = model<Ticket[]>([]);

  /** Texto usado como placeholder na coluna "Valor". */
  readonly valuePlaceholder = TICKET_VALUE_PLACEHOLDER;

  /** Incrementa apenas o `quantity` da linha informada de forma imutável. */
  addTicket(ticket: Ticket): void {
    this.tickets.update((list) =>
      list.map((item) =>
        item.mealId === ticket.mealId
          ? { ...item, quantity: item.quantity + 1 }
          : item
      )
    );
  }

  /** Decrementa apenas o `quantity` da linha informada de forma imutável. */
  removeTicket(ticket: Ticket): void {
    if (ticket.quantity <= 0) {
      return;
    }

    this.tickets.update((list) =>
      list.map((item) =>
        item.mealId === ticket.mealId
          ? { ...item, quantity: item.quantity - 1 }
          : item
      )
    );
  }

  /** Valor exibido na coluna "Valor" formatado em BRL, ou placeholder se não houver valor. */
  displayValue(ticket: Ticket): string {
    const price = ticket.price;
    if (price === null || price === undefined || Number.isNaN(price)) {
      return this.valuePlaceholder;
    }
    return CURRENCY_FORMATTER.format(price);
  }
}
