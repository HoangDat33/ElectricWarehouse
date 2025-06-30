export interface Product {
    sku: string;
    name: string;
    description: string;
    price: number;
    categoryId: string;
    category: {
      name: string;
      description: string;
    };
    unit: string;
    barcode: string;
    batchTracking: boolean;
    expiryDate: string | null;
    createdAt: string;
    updatedAt: string;
    deletedAt: string | null;
  }

export interface Category {
  name: string;
  description: string;
}

  
  