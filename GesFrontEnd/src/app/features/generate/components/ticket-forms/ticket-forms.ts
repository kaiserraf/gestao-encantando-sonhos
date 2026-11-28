import { Component } from '@angular/core';
import { TicketTable } from '../ticket-table/ticket-table';

@Component({
  imports: [TicketTable],
  selector: 'app-ticket-forms',
  styleUrl: './ticket-forms.css',
  templateUrl: './ticket-forms.html',
})
export class TicketForms {}
