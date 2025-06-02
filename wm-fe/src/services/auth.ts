import { post } from './api';
import { API_ENDPOINTS } from '@/constants/api_endpoint';

export const login = async (email: string, password: string) => {
    return post(API_ENDPOINTS.LOGIN, { 
        username: email,
        password: password
     });
};