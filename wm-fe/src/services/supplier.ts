import { get } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getSuppliers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.SUPPLIER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách nhà cung cấp: " + (error?.message || String(error)));
    }
};


export const getUser = async (guid : string) => {
    try {
        const response = await get(API_ENDPOINTS.USER_DETAIL + '/' + guid);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy thông tin người dùng: " + (error?.message || String(error)));
    }
}