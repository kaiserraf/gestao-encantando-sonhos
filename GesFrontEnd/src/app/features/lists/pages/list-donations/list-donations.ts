import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { DonationListTable } from '../../components/donation-list-table/donation-list-table';

@Component({
  imports: [Sidebar, DonationListTable],
  selector: 'app-list-donations',
  styleUrl: './list-donations.css',
  templateUrl: './list-donations.html',
})
export class ListDonations {}
