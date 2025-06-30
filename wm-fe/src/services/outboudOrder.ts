import { get } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getOutboundOrders = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách đơn xuất hàng: " + (error?.message || String(error)));
    }
};

export const getOutboundOrder = async (guid: string) => {
    try {
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_DETAIL +  '/' + guid);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy thông tin đơn xuất hàng: " + (error?.message || String(error)));
    }
};

export const getOutboundOrderItems = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.OUTBOUND_ORDER_ITEM_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách item đơn xuất hàng: " + (error?.message || String(error)));
    }
};