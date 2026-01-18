export interface Item {
  id: number;
  nameEn: string;
  nameAr: string;
  descriptionEn?: string;
  descriptionAr?: string;
  price: number;
  categoryId: number;
  categoryName?: string;
  isMeal: boolean;
  isAvailable: boolean;
  imageUrls: string[];
}
