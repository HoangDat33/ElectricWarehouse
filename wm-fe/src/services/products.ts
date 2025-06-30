import { API_ENDPOINTS } from "@/constants/api_endpoint";
import { get, post, del } from "./api";

export const getProducts = async (
) => {
  try {
    const response = await get(API_ENDPOINTS.PRODUCT_LIST);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API getProducts');
  }
};

export const deleteProduct = async (id: string | number) => {
  try {
    const response = await del(`${API_ENDPOINTS.PRODUCT_DELETE}/${id}`);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API deleteProduct');
  }
};

export const createProduct = async (data: any) => {
  try {
    const response = await post(API_ENDPOINTS.PRODUCT_CREATE, data);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API createProduct');
  }
};

export const updateProduct = async (id: string | number, data: any) => {
  try {
    const response = await post(`${API_ENDPOINTS.PRODUCT_UPDATE}/${id}`, data);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API updateProduct');
  }
};

export const getProductById = async (id: string | number) => {
  try {
    const response = await get(`${API_ENDPOINTS.PRODUCT_DETAIL}/${id}`);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API getProductById');
  }
};
