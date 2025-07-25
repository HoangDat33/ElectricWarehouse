import { API_ENDPOINTS } from '@/constants/api_endpoint';
import { del, get, post, put } from './api'

export const getCustomers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.CUSTOMER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy danh sách khách hàng: " + (error?.message || String(error)));
    }
};



export const getCustomer = async (guid : string) => {
    try {
        const response = await get(API_ENDPOINTS.CUSTOMER_DETAIL + '/' + guid);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi lấy thông tin khách hàng: " + (error?.message || String(error)));
    }
};
export interface CreateCustomerParams {
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    personCode: string;
    taxCode: string;
    customerType: number;
    status: number;
    note?: string;
}

export const createCustomer = async (data: CreateCustomerParams) => {
    try {
        const response = await post(API_ENDPOINTS.CUSTOMER_CREATE, data);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi tạo khách hàng: " + (error?.message || String(error)));
    }
};

export interface UpdateCustomerParams {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    personCode: string;
    taxCode: string;
    customerType: number;
    status: number;
    note?: string;
}
export const updateCustomer = async (data: UpdateCustomerParams) => {
    try {
        const response = await put(API_ENDPOINTS.CUSTOMER_UPDATE, data);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi cập nhật khách hàng: " + (error?.message || String(error)));
    }
};

export const deleteCustomer = async (guid: string) => {
    try {
        const response = await del(API_ENDPOINTS.CUSTOMER_DELETE + "/" + guid);
        return response.data;
    } catch (error: any) {
        throw new Error("Lỗi khi xóa khách hàng: " + (error?.message || String(error)));
    }
}
