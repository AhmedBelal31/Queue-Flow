export interface ApiResponse<T> {
  success: boolean;
  message: string | null;
  data: T;
}

export interface PagedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  errorCode?: string;
  traceId?: string;
  errors?: Record<string, string[]>;
}

export type UserRole = 'Customer' | 'Provider' | 'Employee';

export interface AuthResponse {
  token: string;
  expiresAt: string;
  userId: string;
  actorId: string | null;
  providerId?: string | null;
  email: string;
  role: UserRole;
}

export interface CurrentUser {
  userId: string;
  actorId: string | null;
  providerId?: string | null;
  email: string;
  role: UserRole;
  isActive: boolean;
  createdAt: string;
  displayName: string | null;
  phoneNumber: string | null;
}

export interface AppNotification {
  id: string;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
}
