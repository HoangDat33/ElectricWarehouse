import { get, post } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getInboundOrders = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách đơn nhập hàng: " + (error?.message || String(error)));
    }
};

export const getInboundOrder = async (guid: string) => {
    try {
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_DETAIL +  '/' + guid);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy thông tin đơn nhập hàng: " + (error?.message || String(error)));
    }
};

export const getInboundOrderItems = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.INBOUND_ORDER_ITEM_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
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
    productSerialNumber: string;
    quantity?: number;
  }
  
  export const createInboundOrder = async (params: CreateInboundOrderParams) => {
    try {
      const response = await post(API_ENDPOINTS.INBOUND_ORDER_CREATE, params);
      return response.data;
    } catch (error: any) {
      throw new Error("Lỗi khi thêm mới đơn nhập hàng: " + (error?.message || String(error)));
    }
  };
  


// InboundOrderItem
export const addNewInboundItem = async () => {
    try {
        const response = await post(API_ENDPOINTS.CREATE_USER, {
           
          });
          return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi thêm thành phần đơn nhập hàng: " + (error?.message || String(error)));
    }
}

export const addNewInboundItemFromFile = async () => {
    try {
        const response = await post(API_ENDPOINTS.CREATE_USER, {
           
          });
          return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi thêm thành phần đơn nhập hàng: " + (error?.message || String(error)));
    }
}