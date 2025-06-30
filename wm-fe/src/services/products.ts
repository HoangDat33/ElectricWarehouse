import { API_ENDPOINTS } from "@/constants/api_endpoint";
import { get, post } from "./api";

export const getProducts = async (
) => {
  try {
    const response = await get(API_ENDPOINTS.PRODUCT_LIST);
    return response;
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API getProducts');
  }
};
