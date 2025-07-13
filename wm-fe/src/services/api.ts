import axios, { AxiosRequestConfig } from 'axios';
import { API_ENDPOINTS } from '@/constants/api_endpoint';
import Cookies from 'js-cookie';

const API_URL = process.env.NEXT_PUBLIC_BASE_API_URL;

// Tạo instance của Axios
export const apiClient = axios.create({
    baseURL: API_URL,
    headers: {
        'Content-Type': 'application/json',
    },
    timeout: 10000,
});

// Axios Request Interceptor
apiClient.interceptors.request.use((config) => {
    const token = Cookies.get('token'); // Lấy token từ cookie
    if (token) {
        config.headers['Authorization'] = `Bearer ${token}`;
    }
    return config;
}, (error) => {
    return Promise.reject(error);
});

// Axios Response Interceptor (có thể dùng để refresh token)
apiClient.interceptors.response.use(
    (response) => {
        if (response?.data.success !== undefined) {
            if (response.data.success) {
                return response;
            } else {
                return Promise.reject({
                    message: response.data.message || 'Yêu cầu không thành công',
                    code: response.data.code,
                    response,
                });
            }
        }
        return response;
    },
    async (error) => {
        const originalRequest = error.config;
        if (error.response?.status === 401 && !originalRequest._retry) {
            originalRequest._retry = true;
            const refreshToken = localStorage.getItem('refresh_Token');
            if (refreshToken) {
                try {
                    const { data } = await apiClient.post(API_ENDPOINTS.REFRESH_TOKEN, { refreshToken });
                    localStorage.setItem('token', data.token);
                    originalRequest.headers['Authorization'] = `Bearer ${data.accessToken}`;
                    return apiClient(originalRequest);
                } catch (err) {
                    console.error('Refresh token thất bại:', err);
                }
            }
        }
        return Promise.reject(error);
    }
);

const handleError = (error: any) => {
    if (error.code === 'ECONNABORTED') {
        throw new Error('Hết thời gian yêu cầu: máy chủ không phản hồi kịp thời!');
    }
    if (error.response) {
        console.error('Backend error response:', {
            status: error.response.status,
            statusText: error.response.statusText,
            data: error.response.data,
            url: error.config?.url,
            method: error.config?.method
        });
        
        // Lấy message từ response
        const errorMessage = error.response.data?.message || 
                           error.response.data?.error || 
                           error.response.statusText || 
                           `HTTP ${error.response.status}`;
        throw new Error(errorMessage);
    } else if (error.request) {
        console.error('No response from server:', error.request);
        throw new Error('Không có phản hồi từ máy chủ!');
    } else {
        console.error('Request setup error:', error.message);
        throw new Error('Lỗi thiết lập yêu cầu!');
    }
};

// Method GET
export const get = async (url: string, config?: AxiosRequestConfig) => {
    try {
        return await apiClient.get(url, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method POST
export const post = async (url: string, data: any, config?: AxiosRequestConfig) => {
    try {
        return await apiClient.post(url, data, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method PUT
export const put = async (url: string, data: any, config?: AxiosRequestConfig) => {
    try {
        return await apiClient.put(url, data, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method PATCH
export const patch = async (url: string, data: any, config?: AxiosRequestConfig) => {
    try { 
        return await apiClient.patch(url, data, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method DELETE
export const del = async (url: string, config?: AxiosRequestConfig) => {
    try {
        return await apiClient.delete(url, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method HEAD
export const head = async (url: string, config?: AxiosRequestConfig) => {
    try { 
        return await apiClient.head(url, config);
    } catch (error) {
        throw handleError(error);
    }
};

// Method FormData
// Method POST with FormData
export const postFormData = async (url: string, formData: FormData, config?: AxiosRequestConfig) => {
    try {
        return await apiClient.post(url, formData, {
            ...config,
            headers: {
                ...(config?.headers || {}),
                'Content-Type': 'multipart/form-data',
            },
        });
    } catch (error) {
        throw handleError(error);
    }
};
