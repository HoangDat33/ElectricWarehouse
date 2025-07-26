export interface Zone {
  id: string;
  name: string;
  description: string;
  capacity: number;
  occupiedCapacity: number;
  status: number; // 0: Available, 1: Unavailable
  createdAt: string;
  updatedAt: string;
  deletedAt?: string | null;
}

export interface CreateZoneDto {
  name: string;
  description: string;
  capacity: number;
  status: number;
}

export interface UpdateZoneDto extends CreateZoneDto {}

export interface UpdateOccupiedCapacityDto {
  occupiedCapacity: number;
}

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


export interface Category {
  id: string;
  name: string;
  description: string;
  parentId: string | null;
}
  
export interface Product {
  id: string;
    serialNumber: string;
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
    status: number;
    batchTracking: boolean;
    WarrantyPeriod: string | null;
    createdAt: string;
    updatedAt: string;
    deletedAt: string | null;
  }

export interface DataTableSearchableColumn<TData> {
  id: keyof TData;
  title: string;
}

  
export type InboundOrderItem = {
  id: string;
  inboundOrderId: string;
  inboundOrder: InboundOrder;
  productId: string;
  product: Product;
  zoneId: string;
  quantity: number;
  unitPrice: number;
};

  
  export type Supplier = {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    personCode: string;
    taxCode: string;
    type: string;
    status: number;
    note: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string;
  };

  export type Customer = {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    personCode: string;
    taxCode: string;
    type: number;
    status: number;
    note: string;
    createdAt: string;
    updatedAt: string;
    deletedAt: string;
  }
  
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

  export type InternalTransfer = {
    id: string;
    code: string;
    status: number;
    transferDate: string;
    createdByID: string;
    approvedBy: string | null;
    note: string;
    approvedAt: string | null;
    createdAt: string;
    updatedAt: string;
  };
  
  export type InternalTransferItem = {
    id: string;
    internalTransferId: string;
    internalTransfer: any | null; // Có thể thay 'any' bằng kiểu InternalTransfer nếu đã định nghĩa quan hệ
    productID: string;
    formZoneID: string;
    toZoneID: string;
    itemNote: string;
    status: number; // 0 = Chờ duyệt, 1 = Đã duyệt, ...
    quantity: number;
  };
  