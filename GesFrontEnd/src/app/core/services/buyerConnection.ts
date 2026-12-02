import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { BuyerResponse, BuyersModels } from '../../share/models/BuyersModel';
import { API_BASE_URL } from '../config/api.config';

@Injectable({ providedIn: 'root' })
export class BuyerConnection {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Buyers`;

  postBuyers(buyer: BuyersModels): Observable<BuyerResponse> {
    return this.http.post<BuyerResponse>(this.baseUrl, buyer);
  }

  getBuyers(): Observable<BuyerResponse[]> {
    return this.http.get<BuyerResponse[]>(this.baseUrl);
  }

  getBuyersById(id: number): Observable<BuyerResponse> {
    return this.http.get<BuyerResponse>(`${this.baseUrl}/${id}`);
  }
}

export { BuyerConnection as BuyerService };
