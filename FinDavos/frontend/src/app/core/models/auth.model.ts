export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors: string[];
  correlationId?: string;
}

export interface UserProfile {
  id: string;
  oktaSubjectId: string;
  email: string;
  fullName: string;
  isActive: boolean;
  lastLoginAt?: string;
  roles: string[];
}
