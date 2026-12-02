export interface BuyersModels {
  id?: number;
  name: string;
  phone: string;
  employeeId: number;
  leadBuyerId?: number | null;
}

export interface BuyerResponse extends BuyersModels {
  id: number;
}

export interface BuyerListItem {
  id: number;
  name: string;
  phone: string;
  employeeName: string;
  leadBuyerName: string | null;
}
