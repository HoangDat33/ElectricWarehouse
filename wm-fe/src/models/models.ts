// Định nghĩa các models ở đây để parse dữ liệu nhé
// Ví dụ: Product, User, Customer, ...

export type Zone = {
    id: string;
    name: string;
    description: string;
    capacity: number;
    status: number;
};

export type User = {
    id: string;
    username: string;
    email: string;
    fullName: string;
    phone: string;
    roleName: string;
    status: number;
    zone: Zone;
    createdAt: string; // hoặc Date nếu bạn parse
    updatedAt: string; // hoặc Date nếu bạn parse
    deletedAt: string | null; // nullable
};

export type Role = {
    id: string,
    name: string;
    description: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string | null;
}


export type Category = {
    id: string;
    name: string;
    description: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string | null;
};
  
export type Product = {
    sku: string;
    name: string;
    description: string;
    price: number;
    categoryId: string;
    category: Category;
    unit: string;
    barcode: string;
    batchTracking: boolean;
    expiryDate: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string;
};
  
export type InboundOrderItem = {
  id: string;
  inboundOrderId: string;
  inboundOrder: InboundOrder;
  productId: string;
  product: Product;
  zoneId: string;
  quantity: number;
  unitPrice: number;
  batchNumber: string;
  expiryDate: string | null;
};

  
  export type Supplier = {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    note: string;
    taxCode: string;
    isApproved: boolean;
    status: number;
    createdAt: string;
    updatedAt: string;
    deletedAt: string;
  };
  
  export type InboundOrder = {
    id: string;
    supplierId: string;
    supplier: Supplier;
    code: string;
    status: number;
    totalAmount: number;
    expectedDate: string;
    receivedDate: string;
    note: string;
    createdById: string;
    approvedById: string;
    approvedAt: string;
    createdAt: string;
    updatedAt: string;
    inboundOrderItems: InboundOrderItem[];
  };
  

  export type OutboundOrderItem = {
    id: string;
    outboundOrderId: string;
    outboundOrder: OutboundOrder;
    productId: string;
    product: Product;
    zoneId: string;
    quantity: number;
    unitPrice: number;
    batchNumber: string;
  };
  
  export type Customer = {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string;
  };
  
  export type OutboundOrder = {
    id: string;
    customerId: string;
    customer: Customer;
    code: string;
    status: number;
    totalAmount: number;
    shippingAddress: string;
    shippedDate: string;
    note: string;
    createdById: string;
    approvedById: string;
    approvedAt: string;
    createdAt: string;
    updatedAt: string;
    outboundOrderItems: OutboundOrderItem[];
  };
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
