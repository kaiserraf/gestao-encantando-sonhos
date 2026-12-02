import { Component } from '@angular/core';
import { Create } from '../../components/create/create';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';

@Component({
  imports: [Create, Sidebar],
  selector: 'app-new-ticket-buyer',
  styleUrl: './new-ticket-buyer.css',
  templateUrl: './new-ticket-buyer.html',
})
export class NewTicketBuyer {}
