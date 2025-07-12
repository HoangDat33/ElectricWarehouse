import { API_ENDPOINTS } from '@/constants/api_endpoint';
import { CreateZoneDto, UpdateOccupiedCapacityDto, UpdateZoneDto, Zone } from '@/models/models';
import { get, post, put, del, patch } from './api';

export const getZones = async (query: string = '') => {
    try {
        const prefix = query.length > 0 ? (query.startsWith('?') ? '' : '?') : '';
        const response = await get(API_ENDPOINTS.ZONE_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        console.error("Error in getZones:", error);
        throw new Error("Lỗi khi lấy danh sách zone: " + (error?.message || String(error)));
    }
};

export const getZonesOData = async (query: string = '') => {
    try {
        const prefix = query.length > 0 ? (query.startsWith('?') ? '' : '?') : '';
        const response = await get(API_ENDPOINTS.ZONE_ODATA + prefix + query);
        return response.data;
    } catch (error: any) {
        console.error("Error in getZonesOData:", error);
        throw new Error("Lỗi khi lấy danh sách zone với OData: " + (error?.message || String(error)));
    }
};

export const getAvailableZones = async (query: string = '') => {
    try {
        const prefix = query.length > 0 ? (query.startsWith('?') ? '' : '?') : '';
        const response = await get(`${API_ENDPOINTS.ZONE_LIST}/available${prefix}${query}`);
        return response.data;
    } catch (error: any) {
        console.error("Error in getAvailableZones:", error);
        throw new Error("Lỗi khi lấy danh sách zone trống: " + (error?.message || String(error)));
    }
};

export const getZoneById = async (id: string): Promise<Zone | null> => {
    try {
        const response = await get(`${API_ENDPOINTS.ZONE_LIST}/${id}`);
        if (!response.data) {
            return null;
        }
        return response.data;
    } catch (error: any) {
        console.error("Error in getZoneById:", error);
        if (error.response?.status === 404) {
            return null;
        }
        throw new Error("Lỗi khi lấy thông tin zone: " + (error?.message || String(error)));
    }
};

export const createZone = async (data: CreateZoneDto) => {
    try {
        const response = await post(API_ENDPOINTS.ZONE_LIST, data);
        return response.data;
    } catch (error: any) {
        console.error("Error in createZone:", error);
        throw new Error("Lỗi khi tạo zone: " + (error?.message || String(error)));
    }
};

export const updateZone = async (id: string, data: UpdateZoneDto) => {
    try {
        // Direct mapping: UI status = API status
        const response = await put(`${API_ENDPOINTS.ZONE_LIST}/${id}`, data);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi cập nhật zone: " + (error?.message || String(error)));
    }
};

export const updateZoneOccupiedCapacity = async (id: string, data: UpdateOccupiedCapacityDto) => {
    try {
        const response = await patch(`${API_ENDPOINTS.ZONE_LIST}/${id}/occupied-capacity`, data);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi cập nhật sức chứa đã sử dụng: " + (error?.message || String(error)));
    }
};

export const deleteZone = async (id: string) => {
    try {
        const response = await del(`${API_ENDPOINTS.ZONE_LIST}/${id}`);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi xóa zone: " + (error?.message || String(error)));
    }
};

export const updateZoneStatus = async (id: string, zoneStatus: number) => {
    try {
        // Direct mapping: UI status = API status
        // 0 = Active, 1 = Inactive
        const response = await patch(`${API_ENDPOINTS.ZONE_LIST}/${id}/status`, { Status: zoneStatus });
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi cập nhật trạng thái: " + (error?.message || String(error)));
    }
};