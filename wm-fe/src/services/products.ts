import { API_ENDPOINTS } from "@/constants/api_endpoint";
import { get, post, del, put } from "./api";

export const getProducts = async ( query: string
) => {
  try {
    const prefix = query.startsWith('?') ? '' : '?';
    const response = await get(API_ENDPOINTS.PRODUCT_LIST  + prefix + query);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API getProducts');
  }
};

export const deleteProduct = async (id: string | number) => {
  try {
    const response = await del(`${API_ENDPOINTS.PRODUCT_DELETE}/${id}`);
    return response;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API deleteProduct');
  }
};

export const createProduct = async (data: any) => {
  try {
    const response = await post(API_ENDPOINTS.PRODUCT_CREATE, data);
    return response;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API createProduct');
  }
};

export const updateProduct = async (data: any) => {
  try {
    const response = await put(API_ENDPOINTS.PRODUCT_UPDATE, data);
    return response;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API updateProduct');
  }
};

export const getProductById = async (id: string | number) => {
  try {
    const response = await get(`${API_ENDPOINTS.PRODUCT_DETAIL}/${id}`);
    return response;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API getProductById');
  }
};
