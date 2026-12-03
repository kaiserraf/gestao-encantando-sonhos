import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Buyer, BuyerResponse } from '../../share/models/buyer.model';
import { API_BASE_URL } from '../config/api.config';

@Injectable({ providedIn: 'root' })
export class BuyerService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Buyers`;

  postBuyers(buyer: Buyer): Observable<BuyerResponse> {
    return this.http.post<BuyerResponse>(this.baseUrl, buyer);
  }

  postBuyersBatch(buyers: Buyer[]): Observable<BuyerResponse[]> {
    return this.http.post<BuyerResponse[]>(`${this.baseUrl}/batch`, buyers);
  }

  getBuyers(): Observable<BuyerResponse[]> {
    return this.http.get<BuyerResponse[]>(this.baseUrl);
  }

  getBuyersById(id: number): Observable<BuyerResponse> {
    return this.http.get<BuyerResponse>(`${this.baseUrl}/${id}`);
  }
}
