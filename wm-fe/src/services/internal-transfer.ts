import { get, post, del, put, postFormData } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';


export const getInternalTransfers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.INTERNAL_TRANSFER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy danh sách đơn vận chuyển nội bộ: " + (error?.message || String(error)));
    }
};


export const getInternalTransfer = async (guid: string) => {
  try {
      const response = await get(API_ENDPOINTS.INTERNAL_TRANSFER_DETAIL +  '/' + guid);
      return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi lấy thông tin đơn vận chuyển nội bộ: " + (error?.message || String(error)));
  }
};


export const getInternalTransfersItem = async (query: string) => {
  try {
      const prefix = query.startsWith('?') ? '' : '?';
      const response = await get(API_ENDPOINTS.INTERNAL_TRANSFER_ITEM_LIST + prefix + query);
      return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi lấy thành phần đơn vận chuyển nội bộ: " + (error?.message || String(error)));
  }
};