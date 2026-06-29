export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface ApiErrorResponse {
  success: boolean;
  message: string;
  errors: string[];
}

export interface LoginRequest {
  userName: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresAt: string;
  userName: string;
  fullName: string;
  role: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ApplicationListItem {
  id: string;
  applicationNumber: string;
  citizenFullName: string;
  tcKimlikNo: string;
  supportType: number;
  supportTypeName: string;
  status: number | string;
  statusName: string;
  assignedPersonnelName?: string;
  createdDate: string;
  updatedDate?: string;
}

export interface ApplicationDetail extends ApplicationListItem {
  description: string;
  phoneNumber: string;
  birthDate: string;
  citizenId: string;
  assignedPersonnelId?: string;
}

export interface CreateApplicationRequest {
  tcKimlikNo: string;
  firstName: string;
  lastName: string;
  birthDate: string;
  phoneNumber: string;
  supportType: number;
  description: string;
}

export interface ApplicationNote {
  id: string;
  note: string;
  createdByName: string;
  createdDate: string;
}
