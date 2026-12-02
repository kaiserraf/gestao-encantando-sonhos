export interface Ticket {
  /** ID da refeição/marmita no banco de dados. */
  mealId: number;
  /** Nome do tipo de ingresso. */
  name: string;
  /** Preço unitário do ingresso em reais. */
  price?: number | null;
  /** Quantidade selecionada na linha. */
  quantity: number;
}

export interface CreateTicketDto {
  cleared: boolean;
  mealId: number;
  buyerId: number;
}

export interface TicketResponse {
  id: number;
  buyDate: string;
  cleared: boolean;
  clearedDate?: string | null;
  mealId: number;
  buyerId: number;
}

export type TicketStatusType = 'Pago' | 'Usado' | 'Cancelado' | 'Reservado';

export interface TicketListItem {
  id: number;
  buyerName: string;
  mealName: string;
  buyDate: string;
  status: TicketStatusType;
  clearedDate: string | null;
}
