import { Component, computed, input, output, viewChild } from '@angular/core';
import { LucideX } from '@lucide/angular';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { BuyerListItem } from '../../../../share/models/buyer.model';
import { TicketListTable } from '../ticket-list-table/ticket-list-table';

@Component({
  imports: [TicketListTable, Buttons, LucideX],
  selector: 'app-ticket-list-modal',
  styleUrl: './ticket-list-modal.css',
  templateUrl: './ticket-list-modal.html',
  host: {
    '(document:keydown.escape)': 'close()',
  },
})
export class TicketListModal {
  buyer = input.required<BuyerListItem>();
  closed = output<void>();

  ticketOwnerBuyerId = computed(() => this.buyer().leadBuyerId ?? this.buyer().id);

  private readonly ticketTable = viewChild(TicketListTable);

  isClearAllDisabled = computed(() => {
    const table = this.ticketTable();
    if (!table) {
      return true;
    }

    return table.isLoading() || table.isClearingAll() || !table.hasPendingTickets();
  });

  /** Emite o evento de fechamento da modal. */
  close(): void {
    this.closed.emit();
  }

  /** Fecha a modal ao clicar no backdrop externo ao conteúdo. */
  onBackdropClick(event: MouseEvent): void {
    if (event.target === event.currentTarget) {
      this.close();
    }
  }

  /** Dispara a baixa em todos os ingressos pendentes do comprador exibido. */
  clearAllTickets(): void {
    if (this.isClearAllDisabled()) {
      return;
    }

    this.ticketTable()?.clearAllTickets();
  }
}
