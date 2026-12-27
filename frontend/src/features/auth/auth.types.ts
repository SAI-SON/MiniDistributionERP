export interface LoginRequest {
  username: string;
  password: string;
}

export interface AuthUser {
  id: number;
  username: string;
  name: string;
  role: "Administrator";
}

export interface LoginResponse {
  token?: string;
  accessToken?: string;
  expiresAt?: string;
}

export interface UserResponse {
  id: number;
  username: string;
  fullName: string;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}
