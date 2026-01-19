export interface IngredientQuantity {
    ingredientId: number;
    quantity: number;
  }
  
  export interface Item {
    id?: number;
    nameEn: string;
    nameAr: string;
    descriptionEn: string;
    descriptionAr: string;
    price: number;
    categoryId: number;
    isMeal: boolean;
    isAvailable: boolean;
    imageUrls: string[];
    quantity?: number; 
  }
  