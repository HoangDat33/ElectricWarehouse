import { API_ENDPOINTS } from "@/constants/api_endpoint";
import { get, post } from "@/services/api";

export const getCategory = async () => {
  try {
    return await get(API_ENDPOINTS.CATEGORY_LIST);
  } catch (error: any) {
    throw new Error(error?.message || 'Lỗi gọi API getCategory');
  }
};

export const getCategoryById = async (id: number) => {
  try {
      return await get(API_ENDPOINTS.CATEGORIES_DETAIL + '/' + id);
  } catch (error: any) {
      throw new Error("Lỗi khi lấy danh mục: " + (error?.message || String(error)));
  }
};

export const createCategory = async (name: string, description: string) => {
  try {
      return await post(API_ENDPOINTS.CATEGORIES_CREATE, {
          name: name,
          description: description
      });
  } catch (error: any) {
      throw new Error("Lỗi khi tạo danh mục: " + (error?.message || String(error)));
  }
};

export const updateCategory = async (id: number, name: string, description: string) => {
  try {
      return await post(API_ENDPOINTS.CATEGORIES_UPDATE, {
          id: id,
          name: name,
          description: description
      });
  } catch (error: any) {
      throw new Error("Lỗi khi cập nhật danh mục: " + (error?.message || String(error)));
  }
};

export const deleteCategory = async (id: number) => {
  try {
      return await del(API_ENDPOINTS.CATEGORIES_DELETE + '/' + id);
  } catch (error: any) {
      throw new Error("Lỗi khi xóa danh mục: " + (error?.message || String(error)));
  }
};