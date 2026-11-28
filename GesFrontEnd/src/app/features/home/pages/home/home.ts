import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { BuyerForms } from '../../../generate/components/buyer-forms/buyer-forms';
import { Create } from '../../../generate/components/create/create';

@Component({
  imports: [Sidebar, Create],
  selector: 'app-home',
  styleUrl: './home.css',
  templateUrl: './home.html',
})
export class Home {}
