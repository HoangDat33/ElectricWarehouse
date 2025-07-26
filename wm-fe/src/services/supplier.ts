import { del, get, post, put } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getSuppliers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.SUPPLIER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi lấy danh sách nhà cung cấp: " + (error?.message || String(error)));
    }
};


export const getSupplier = async (guid : string) => {
    try {
        const response = await get(API_ENDPOINTS.SUPPLIER_DETAIL + '/' + guid);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi lấy thông tin nhà cung cấp: " + (error?.message || String(error)));
    }
}


export interface CreateSupplierParams {
  name: string;
  email: string;
  phone: string;
  address: string;
  contactPerson: string;
  personCode: string;
  taxCode: string;
  supplierType: number;
  status: number;
  note?: string;
}

export const createSupplier = async (data: CreateSupplierParams) => {
    try {
        const response = await post(API_ENDPOINTS.SUPPLIER_CREATE, data);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi tạo nhà cung cấp: " + (error?.message || String(error)));
    }
};

export interface UpdateSupplierParams {
    id: string;
    name: string;
    email: string;
    phone: string;
    address: string;
    contactPerson: string;
    personCode: string;
    taxCode: string;
    supplierType: number;
    status: number;
    note?: string;
}

export const updateSupplier = async (data: UpdateSupplierParams) => {
    try {
        const response = await put(API_ENDPOINTS.SUPPLIER_UPDATE, data);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi cập nhật nhà cung cấp: " + (error?.message || String(error)));
    }
};

export const deleteSupplier = async (guid: string) => {
    try {
        const response = await del(API_ENDPOINTS.SUPPLIER_DELETE + "/" + guid);
        return response.data;
    } catch (error: any) {
        if (error.response?.status === 401) {
            throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
          }
          if (error.response?.status === 403) {
            throw new Error('Bạn không được phép thực hiện hành động này.');
          }
        throw new Error("Lỗi khi xóa nhà cung cấp: " + (error?.message || String(error)));
    }
}