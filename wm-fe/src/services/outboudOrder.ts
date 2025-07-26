import { get, post, put, del, postFormData } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getOutboundOrders = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy danh sách đơn xuất hàng: " + (error?.message || String(error)));
    }
};

export const getOutboundOrder = async (guid: string) => {
    try {
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_DETAIL +  '/' + guid);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy thông tin đơn xuất hàng: " + (error?.message || String(error)));
    }
};

export const getOutboundOrderItems = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_ITEM_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy danh sách item đơn xuất hàng: " + (error?.message || String(error)));
    }
};

export interface CreateOutboundOrderParams {
    code: string;
    customerId: string;
    totalAmount: number;
    shippingAddress: string;
    shippedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
    zoneId?: string;
    productSerialNumber?: string;
    quantity?: number;
  }
  
  export const createOutboundOrder = async (params: CreateOutboundOrderParams) => {
    try {
      const response = await post(API_ENDPOINTS.OUTBOUND_ORDER_CREATE, params);
      return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi thêm mới đơn xuất hàng: " + (error?.message || String(error)));
    }
  };

  export interface CreateOutboundOrderFromFileParams {
    code: string;
    customerId: string;
    totalAmount: number;
    shippingAddress: string;
    shippedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
    fileItem: File;
  }
  export const createOutboundOrderFromFile = async (params: CreateOutboundOrderFromFileParams) => {
    try {
      const formData = new FormData();
  
      formData.append('Code', params.code);
      formData.append('CustomerId', params.customerId);
      formData.append('TotalAmount', String(params.totalAmount));
      formData.append('ShippingAddress', String(params.shippingAddress));
      formData.append('ShippedDate', String(params.shippedDate));
      formData.append('Note', params.note);
      formData.append('Status', String(params.status));
  
      if (params.createdById) {
        formData.append('CreatedById', params.createdById);
      }
  
      if (params.approvedById) {
        formData.append('ApprovedById', params.approvedById);
      }
  
      formData.append('FileItem', params.fileItem);
  
      const response = await postFormData(API_ENDPOINTS.OUTBOUND_ORDER_CREATE_FROM_FILE, formData);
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

  export interface UpdateOutboundOrderParams {
    id: string;
    code: string;
    customerId: string;
    totalAmount: number;
    shippingAddress: string;
    shippedDate: number;
    note: string;
    status: number;
    createdById?: string;
    approvedById?: string;
  }
  export const updateOutboundOrder = async (params: UpdateOutboundOrderParams) => {
    try {
      const response = await put(API_ENDPOINTS.OUTBOUND_ORDER_UPDATE, params);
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

export const removeOutboundOrder = async (id: string) => {
    try {
        const response = await del(API_ENDPOINTS.OUTBOUND_ORDER_DELETE + '/' + id);
        return response.data;
      } catch (error: any) {
        if (error.response?.status === 401) {
          throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
        }
        if (error.response?.status === 403) {
          throw new Error('Bạn không được phép thực hiện hành động này.');
        }
        throw new Error("Lỗi khi xóa đơn xuất hàng: " + (error?.message || String(error)));
      }
  }


// OutboundOrderItem
export interface CreateOutboundOrderItemParams {
    outboundOrderId: string,
    zoneId?: string;
    productSerialNumber: string;
    quantity?: number;
  }
export const addNewOutboundItem = async ( params: CreateOutboundOrderItemParams ) => {
    try {
        const response = await post(API_ENDPOINTS.OUTBOUND_ORDER_ITEM_CREATE, params);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi thêm thành phần đơn xuất hàng: " + (error?.message || String(error)));
    }
}

export const removeOutboundOrderItem = async (id: string) => {
    try {
        const response = await del(API_ENDPOINTS.OUTBOUND_ORDER_ITEM_DELETE + '/' + id);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi xóa thành phần đơn xuất hàng: " + (error?.message || String(error)));
    }
}

export interface CreateOutboundOrderItemFromFileParams {
  outboundOrderId: string;
  fileItem: File;
}

export const createOutboundOrderItemFromFile = async (params: CreateOutboundOrderItemFromFileParams) => {
  try {
    const formData = new FormData();
    formData.append('OutboundOrderId', params.outboundOrderId);
    formData.append('FileItem', params.fileItem);

    const response = await postFormData(API_ENDPOINTS.OUTBOUND_ORDER_ITEM_CREATE_FROM_FILE, formData);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error("Lỗi khi thêm mới đơn xuất hàng: " + (error?.message || String(error)));
  }
};

export const getOutboundOrderForCustomer = async (customerId: string, query: string) => {
  try {
    const prefix = query.startsWith('?') ? '' : '?';
    const url = `${API_ENDPOINTS.OUTBOUND_ORDER_FOR_CUSTOMER_LIST}/${customerId}${prefix}${query}`;
    const response = await get(url);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error("Lỗi khi lấy danh sách đơn xuất hàng theo khách hàng: " + (error?.message || String(error)));
  }
};