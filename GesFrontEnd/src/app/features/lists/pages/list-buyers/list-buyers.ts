import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { BuyerListTable } from '../../components/buyer-list-table/buyer-list-table';

@Component({
  imports: [Sidebar, BuyerListTable],
  selector: 'app-list-buyers',
  styleUrl: './list-buyers.css',
  templateUrl: './list-buyers.html',
})
export class ListBuyers {}
