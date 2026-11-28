import { Component } from '@angular/core';
import { Buttons } from '../../../../share/components/buttons/buttons';
import { TicketForms } from '../ticket-forms/ticket-forms';
import { BuyerForms } from '../buyer-forms/buyer-forms';

@Component({
  imports: [Buttons, BuyerForms, TicketForms],
  selector: 'app-create',
  styleUrl: './create.css',
  templateUrl: './create.html',
})
export class Create {}
