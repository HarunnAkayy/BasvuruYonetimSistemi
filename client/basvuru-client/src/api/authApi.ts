import { axiosInstance } from './axiosInstance';
import type { ApiResponse, LoginRequest, LoginResponse } from '../types';

export const authApi = {
  login: async (request: LoginRequest) => {
    const { data } = await axiosInstance.post<ApiResponse<LoginResponse>>('/auth/login', request);
    return data;
  },
};
