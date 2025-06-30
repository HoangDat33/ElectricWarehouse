export interface Product {
    id: string;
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

export interface DataTableSearchableColumn<TData> {
  id: keyof TData;
  title: string;
}

export interface Category {
  id: string;
  name: string;
  description: string;
  parentId: string | null;
}
