// src/app/models/category.model.ts
export interface Category {
    id: number;
    nameEn: string;
    nameAr: string;
    descriptionEn?: string;
    descriptionAr?: string;
    imageUrl?: string;
    isActive: boolean;
    createdAt?: string;
  }
  