import { API_ENDPOINTS } from '@/constants/api_endpoint';
import { get } from './api'

export const getCustomers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.CUSTOMER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách khách hàng: " + (error?.message || String(error)));
    }
};