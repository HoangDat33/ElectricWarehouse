import { get, post, patch } from './api'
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

export const getZonesAvailable = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.ZONE_AVAILABLE + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách zone: " + (error?.message || String(error)));
    }
};

export const updateZoneOccupiedCapacity = async (zoneId: string, occupiedCapacity: number) => {
    try {
        const endpoint = API_ENDPOINTS.ZONE_UPDATE_CAPACITY.replace(':id', zoneId);
        console.log('Gọi API endpoint:', endpoint);
        console.log('Payload:', { occupiedCapacity });
        
        const response = await patch(endpoint, { occupiedCapacity });
        console.log('API response:', response);
        
        return response.data;
    } catch (error: any) {
        console.error('Lỗi API updateZoneOccupiedCapacity:', error);
        throw new Error("Lỗi khi cập nhật occupied capacity của zone: " + (error?.message || String(error)));
    }
};

export const getZoneByID = async (zoneId: string) => {
    try {
        const endpoint = API_ENDPOINTS.ZONE_LIST + '/' + zoneId;
        const response = await get(endpoint);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy thông tin zone: " + (error?.message || String(error)));
    }
};