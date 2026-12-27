import { apiRequest } from "../../lib/api";

import type {
  LoginRequest,
  LoginResponse,
  UserResponse
} from "./auth.types";

export const authService = {
  login(credentials: LoginRequest) {
    return apiRequest<LoginResponse>(
      "/auth/login",
      {
        method: "POST",
        body: JSON.stringify(credentials)
      },
      null
    );
  },

  getCurrentUser(token: string, signal?: AbortSignal) {
    return apiRequest<UserResponse>(
      "/auth/me",
      {
        method: "GET",
        signal
      },
      token
    );
  },

  logout(token: string) {
    return apiRequest<unknown>(
      "/auth/logout",
      {
        method: "POST"
      },
      token
    );
  }
};
