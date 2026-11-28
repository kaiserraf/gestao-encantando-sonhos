import { Component } from '@angular/core';
import { Buttons } from '../../../../share/components/buttons/buttons';

@Component({
  imports: [Buttons],
  selector: 'app-ticket-table',
  styleUrl: './ticket-table.css',
  templateUrl: './ticket-table.html',
})
export class TicketTable {
  quantity: number = 0;

  addTicket(){
    this.quantity += 1;
  }

  removeTicket(){
    this.quantity -= 1;
  }
}
