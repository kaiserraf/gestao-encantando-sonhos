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
    return this.http.post<TicketResponse[]>(`${this.baseUrl}/batch`, tickets);
  }

  getTickets(): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(this.baseUrl);
  }

  clearedTicket(id: number): Observable<boolean> {
    return this.http.post<boolean>(`${this.baseUrl}/${id}`, null);
  }
}