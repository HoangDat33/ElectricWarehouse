import { get, post } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint'

export const getZones = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.ZONE_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách zone: " + (error?.message || String(error)));
    }
};
