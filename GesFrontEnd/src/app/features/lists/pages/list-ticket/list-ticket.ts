import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { TicketListTable } from '../../components/ticket-list-table/ticket-list-table';

@Component({
  imports: [Sidebar, TicketListTable],
  selector: 'app-list-ticket',
  styleUrl: './list-ticket.css',
  templateUrl: './list-ticket.html',
})
export class ListTicket {}
