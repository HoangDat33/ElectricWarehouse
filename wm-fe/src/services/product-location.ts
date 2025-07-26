import { get, post, put, del } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint'

export const getProductLocations = async (query: string = '') => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.PRODUCT_LOCATION_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi lấy danh sách product location: " + (error?.message || String(error)));
    }
};

export const getProductLocationById = async (id: string) => {
    try {
        const response = await get(API_ENDPOINTS.PRODUCT_LOCATION_DETAIL + '/' + id);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi lấy thông tin product location: " + (error?.message || String(error)));
    }
};

export const createProductLocation = async (data: { productId: string; zoneId: string }) => {
    try {
        const response = await post(API_ENDPOINTS.PRODUCT_LOCATION_CREATE, data);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi tạo product location: " + (error?.message || String(error)));
    }
};

export const updateProductLocation = async (data: { id: string; productId: string; zoneId: string }) => {
    try {
        const response = await put(API_ENDPOINTS.PRODUCT_LOCATION_UPDATE, data);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi cập nhật product location: " + (error?.message || String(error)));
    }
};

export const deleteProductLocation = async (id: string) => {
    try {
        const response = await del(API_ENDPOINTS.PRODUCT_LOCATION_DELETE + '/' + id);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi xóa product location: " + (error?.message || String(error)));
    }
}; 