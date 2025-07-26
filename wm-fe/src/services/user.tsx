import { get, post } from './api'
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const getUsers = async (query: string) => {
    try {
        const prefix = query.startsWith('?') ? '' : '?';
        const response = await get(API_ENDPOINTS.USER_LIST + prefix + query);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy danh sách người dùng: " + (error?.message || String(error)));
    }
};


export const getUser = async (guid : string) => {
    try {
        const response = await get(API_ENDPOINTS.USER_DETAIL + '/' + guid);
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy thông tin người dùng: " + (error?.message || String(error)));
    }
}


export const updateProfile = async (fullname: string, email: string, phone: string) => {
    try {
        const response = await post(API_ENDPOINTS.UPDATE_PROFILE, {
            fullname,
            email,
            phone
        });
        return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
        throw new Error("Lỗi khi lấy thông tin người dùng: " + (error?.message || String(error)));
    }
}

export const updateUser = async (
  id: string,
  fullname: string,
  email: string,
  phone: string,
  roleId: string,
  isActive: string,
  zoneIds: string[]
) => {
  try {
    const response = await post(API_ENDPOINTS.USER_UPDATE, {
      id,
      fullname,
      email,
      phone,
      role: roleId,
      isActive,
      zoneId: zoneIds,
    });
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error("Lỗi khi cập nhật người dùng: " + (error?.message || String(error)));
  }
}

export const createUser = async (
    username: string,
    fullname: string,
    email: string,
    phone: string,
    roleId: string,
    isActive: string,
    zoneIds: string[]
  ) => {
    try {
      const response = await post(API_ENDPOINTS.CREATE_USER, {
        username,
        fullname,
        email,
        phone,
        role: roleId,
        isActive,
        zoneId: zoneIds,
      });
      return response.data;
    } catch (error: any) {
      if (error.response?.status === 401) {
        throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
      }
      if (error.response?.status === 403) {
        throw new Error('Bạn không được phép thực hiện hành động này.');
      }
      throw new Error("Lỗi khi thêm mới người dùng: " + (error?.message || String(error)));
    }
  }