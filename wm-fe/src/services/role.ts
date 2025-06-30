import { get, post } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint'

export const getRoles = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.ROLE_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách role: " + (error?.message || String(error)));
    }
};
