export type ProductDisplayUnit = 'kg' | 'g' | 'ml' | 'L' | 'UN';

export interface CreateProductDto {
  name: string;
  categories: string[];
  unitType: string;
  unitExibe: ProductDisplayUnit;
  conversionFactor: number;
  saleValue: number;
}

export interface ProductResponse {
  id: number;
  name: string;
  unitType: string;
  quantity: number;
  saleValue: number;
}
