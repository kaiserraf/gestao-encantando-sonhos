export interface Buyer {
  id?: number;
  name: string;
  phone: string;
  employeeId: number;
  leadBuyerId?: number | null;
}

export interface BuyerResponse extends Buyer {
  id: number;
}

export interface BuyerListItem {
  id: number;
  name: string;
  phone: string;
  employeeName: string;
  leadBuyerName: string | null;
}
