import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateDonationDto, DonationResponse } from '../../share/models/donation.model';
import { API_BASE_URL } from '../config/api.config';

@Injectable({ providedIn: 'root' })
export class DonationService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Donation`;

  getDonations(): Observable<DonationResponse[]> {
    return this.http.get<DonationResponse[]>(this.baseUrl);
  }

  createDonation(donation: CreateDonationDto): Observable<DonationResponse> {
    return this.http.post<DonationResponse>(this.baseUrl, donation);
  }
}
