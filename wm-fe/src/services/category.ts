import { API_ENDPOINTS } from "@/constants/api_endpoint";
import { get, post, del, put } from "@/services/api";

export const getCategory = async (query: string) => {
  try {
    const prefix = query.startsWith('?') ? '' : '?';
    const url = `${API_ENDPOINTS.CATEGORY_LIST}${prefix}${query}`;
    const response = await get(url);
    return response.data;
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
    throw new Error(error?.message || 'Lỗi gọi API getCategory');
  }
};


export const getCategoryById = async (id: string) => {
  try {
      return await get(API_ENDPOINTS.CATEGORIES_DETAIL + '/' + id);
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi lấy danh mục: " + (error?.message || String(error)));
  }
};

export const createCategory = async (name: string, description: string, parentId?: string) => {
  try {
      return await post(API_ENDPOINTS.CATEGORIES_CREATE, {
          name: name,
          description: description,
          parentId: parentId,
      });
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi tạo danh mục: " + (error?.message || String(error)));
  }
};

export const updateCategory = async (id: string, data: { name: string, description: string, parentId?: string }) => {
  try {
      return await put(API_ENDPOINTS.CATEGORIES_UPDATE, {
          id: id,
          ...data
      });
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi cập nhật danh mục: " + (error?.message || String(error)));
  }
};

export const deleteCategory = async (id: string) => {
  try {
      return await del(API_ENDPOINTS.CATEGORIES_DELETE + '/' + id);
  } catch (error: any) {
    if (error.response?.status === 401) {
      throw new Error('Bạn không có quyền truy cập. Vui lòng đăng nhập lại.');
    }
    if (error.response?.status === 403) {
      throw new Error('Bạn không được phép thực hiện hành động này.');
    }
      throw new Error("Lỗi khi xóa danh mục: " + (error?.message || String(error)));
  }
};