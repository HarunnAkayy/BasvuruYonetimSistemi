import { toApiStatus } from '../utils/applicationStatus';
import { axiosInstance } from './axiosInstance';
import type {
  ApiResponse,
  ApplicationDetail,
  ApplicationListItem,
  ApplicationNote,
  CreateApplicationRequest,
  PagedResult,
} from '../types';

export interface ApplicationQuery {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  sortBy?: string;
  sortDescending?: boolean;
  status?: number;
  supportType?: number;
}

export const applicationApi = {
  getAll: async (query: ApplicationQuery) => {
    const { data } = await axiosInstance.get<ApiResponse<PagedResult<ApplicationListItem>>>('/applications', { params: query });
    return data;
  },

  getById: async (id: string) => {
    const { data } = await axiosInstance.get<ApiResponse<ApplicationDetail>>(`/applications/${id}`);
    return data;
  },

  create: async (request: CreateApplicationRequest | { supportType: number; description: string }) => {
    const { data } = await axiosInstance.post<ApiResponse<ApplicationDetail>>('/applications', request);
    return data;
  },

  updateStatus: async (id: string, status: number | string, assignedPersonnelId?: string) => {
    const { data } = await axiosInstance.patch<ApiResponse<ApplicationDetail>>(`/applications/${id}/status`, {
      status: toApiStatus(status),
      assignedPersonnelId,
    });
    return data;
  },

  delete: async (id: string) => {
    const { data } = await axiosInstance.delete<ApiResponse<object>>(`/applications/${id}`);
    return data;
  },

  getNotes: async (id: string) => {
    const { data } = await axiosInstance.get<ApiResponse<ApplicationNote[]>>(`/applications/${id}/notes`);
    return data;
  },

  addNote: async (id: string, note: string) => {
    const { data } = await axiosInstance.post<ApiResponse<ApplicationNote>>(`/applications/${id}/notes`, { note });
    return data;
  },
};
