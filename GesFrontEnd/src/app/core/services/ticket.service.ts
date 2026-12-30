import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { CreateTicketDto, TicketResponse } from '../../share/models/ticket.model';

@Injectable({ providedIn: 'root' })
export class TicketService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = `${API_BASE_URL}/Tickets`;

  createTicket(ticket: CreateTicketDto): Observable<TicketResponse> {
    return this.http.post<TicketResponse>(this.baseUrl, ticket);
  }

  createTicketsBatch(tickets: CreateTicketDto[]): Observable<TicketResponse[]> {
    return this.http.post<TicketResponse[]>(`${this.baseUrl}/create/batch`, tickets);
  }

  getTickets(): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(this.baseUrl);
  }

  getTicketsByBuyerId(buyerId: number): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(`${this.baseUrl}/Filter`, {
      params: { buyerId },
    });
  }

  clearedTicket(id: number): Observable<TicketResponse> {
    return this.http.post<TicketResponse>(`${this.baseUrl}/${id}`, null);
  }

  clearedTicketsByBuyer(buyerId: number): Observable<TicketResponse[]> {
    return this.http.post<TicketResponse[]>(`${this.baseUrl}/cleared/batch/${buyerId}`, null);
  }
}
