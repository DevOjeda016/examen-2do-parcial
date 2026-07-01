export interface Product {
  id: number;
  name: string;
  description: string | null;
  price: number;
  imageUrl: string;
  categoryId: number;
  categoryName: string;
}
