import { post } from './api';
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const login = async (username: string, password: string) => {
    try {
        return await post( API_ENDPOINTS.LOGIN , {
            username: username,
            password: password,
        });
    } catch (error: any) {
    throw new Error(" " + error);
  }
}; 