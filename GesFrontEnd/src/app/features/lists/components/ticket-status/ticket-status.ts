import { Component, computed, input } from '@angular/core';
import { TicketStatusType } from '../../../../share/models/ticket.model';

const STATUS_CLASS_MAP: Record<TicketStatusType, string> = {
  Pago: 'status-green',
  Usado: 'status-gray',
  Cancelado: 'status-red',
  Reservado: 'status-yellow',
};

@Component({
  imports: [],
  selector: 'app-ticket-status',
  styleUrl: './ticket-status.css',
  templateUrl: './ticket-status.html',
})
export class TicketStatus {
  /** Status atual do ingresso. */
  status = input<TicketStatusType>('Pago');

  /** Classe CSS correspondente ao status informado. */
  readonly statusClass = computed(() => STATUS_CLASS_MAP[this.status()]);
}
