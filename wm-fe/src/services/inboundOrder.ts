import { get, post, del, put, postFormData } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getInboundOrders = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy danh sách đơn nhập hàng: " + (error?.message || String(error)));
    }
};

export const getInboundOrder = async (guid: string) => {
    try {
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_DETAIL +  '/' + guid);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy thông tin đơn nhập hàng: " + (error?.message || String(error)));
    }
};

export const getInboundOrderItems = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_ITEM_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi lấy danh sách item đơn nhập hàng: " + (error?.message || String(error)));
    }
};

export interface CreateInboundOrderParams {
    code: string;
    supplierId: string;
    totalAmount: number;
    expectedDate: number;
    receivedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
    zoneId?: string;
    productSerialNumber?: string;
    quantity?: number;
  }
  
  export const createInboundOrder = async (params: CreateInboundOrderParams) => {
    try {
      const response = await post(API_ENDPOINTS.INBOUND_ORDER_CREATE, params);
      return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi thêm mới đơn nhập hàng: " + (error?.message || String(error)));
    }
  };

  export interface CreateInboundOrderFromFileParams {
    code: string;
    supplierId: string;
    totalAmount: number;
    expectedDate: number;
    receivedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
    fileItem: File;
  }
  
  export const createInboundOrderFromFile = async (params: CreateInboundOrderFromFileParams) => {
    try {
      const formData = new FormData();
  
      formData.append('Code', params.code);
      formData.append('SupplierId', params.supplierId);
      formData.append('TotalAmount', String(params.totalAmount));
      formData.append('ExpectedDate', String(params.expectedDate));
      formData.append('ReceivedDate', String(params.receivedDate));
      formData.append('Note', params.note);
      formData.append('Status', String(params.status));
  
      if (params.createdById) {
        formData.append('CreatedById', params.createdById);
      }
  
      if (params.approvedById) {
        formData.append('ApprovedById', params.approvedById);
      }
  
      formData.append('FileItem', params.fileItem);
  
      const response = await postFormData(API_ENDPOINTS.INBOUND_ORDER_CREATE_FROM_FILE, formData);
      return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi thêm mới đơn nhập hàng: " + (error?.message || String(error)));
    }
  };
  
  export interface UpdateInboundOrderParams {
    id: string;
    code: string;
    supplierId: string;
    totalAmount: number;
    expectedDate: number;
    receivedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
  }
  export const updateInboundOrder = async (params: UpdateInboundOrderParams) => {
    try {
      const response = await put(API_ENDPOINTS.INBOUND_ORDER_UPDATE, params);
      return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi cập nhật đơn nhập hàng: " + (error?.message || String(error)));
    }
  };

  export const removeInboundOrder = async (id: string) => {
    try {
        const response = await del(API_ENDPOINTS.INBOUND_ORDER_DELETE + '/' + id);
        return response.data;
      } catch (error: any) {
        throw new Error("Lỗi khi xóa đơn nhập hàng: " + (error?.message || String(error)));
      }
  }

// InboundOrderItem
export interface CreateInboundOrderItemParams {
    inboundOrderId: string,
    zoneId?: string;
    productSerialNumber: string;
    quantity?: number;
  }
export const addNewInboundItem = async ( params: CreateInboundOrderItemParams ) => {
    try {
        const response = await post(API_ENDPOINTS.INBOUND_ORDER_ITEM_CREATE, params);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi thêm thành phần đơn nhập hàng: " + (error?.message || String(error)));
    }
}

export const removeInboundOrderItem = async (id: string) => {
    try {
        const response = await del(API_ENDPOINTS.INBOUND_ORDER_ITEM_DELETE + '/' + id);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi xóa thành phần đơn nhập hàng: " + (error?.message || String(error)));
    }
}

export interface CreateInboundOrderItemFromFileParams {
  inboundOrderId: string;
  fileItem: File;
}

export const createInboundOrderItemFromFile = async (params: CreateInboundOrderItemFromFileParams) => {
  try {
    const formData = new FormData();
    formData.append('InboundOrderId', params.inboundOrderId);
    formData.append('FileItem', params.fileItem);

    const response = await postFormData(API_ENDPOINTS.INBOUND_ORDER_ITEM_CREATE_FROM_FILE, formData);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error("Lỗi khi thêm mới đơn nhập hàng: " + (error?.message || String(error)));
  }
};

export const getInboundOrderForSupplier = async (supplierId: string, query: string) => {
  try {
    const prefix = query.startsWith('?') ? '' : '?';
    const url = `${API_ENDPOINTS.INBOUND_ORDER_FOR_SUPPLIER_LIST}/${supplierId}${prefix}${query}`;
    const response = await get(url);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error("Lỗi khi lấy danh sách đơn nhập hàng theo nhà cung cấp: " + (error?.message || String(error)));
  }
};

