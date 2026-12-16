import { Component } from '@angular/core';
import { Sidebar } from '../../../../core/layout/sidebar/sidebar';
import { DonationCreate } from '../../components/donation-create/donation-create';

@Component({
  imports: [DonationCreate, Sidebar],
  selector: 'app-new-donation',
  styleUrl: './new-donation.css',
  templateUrl: './new-donation.html',
})
export class NewDonation {}
