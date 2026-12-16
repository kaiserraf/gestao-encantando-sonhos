export interface CreateDonationDto {
  productId: number;
  quantityAdded: number;
  buyValue: number;
  origin: string;
}

export interface DonationResponse {
  id: number;
  productId: number;
  quantityAdded: number;
  donationDate: string;
  buyValue?: number | null;
  origin?: string | null;
}

export interface DonationListItem {
  id: number;
  productName: string;
  quantityAdded: number;
  buyValue: number | null;
  origin: string | null;
  donationDate: string;
}
