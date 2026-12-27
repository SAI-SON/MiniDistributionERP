import type { ApiResponse } from "../features/auth/auth.types";

const API_URL = import.meta.env.VITE_API_URL?.replace(/\/+$/, "");

// Local project: sessionStorage.
// Production deployments should consider HttpOnly cookie authentication.
export const TOKEN_KEY = "erp_access_token";

export async function apiRequest<T>(
  endpoint: string,
  options: RequestInit = {},
  token: string | null = sessionStorage.getItem(TOKEN_KEY)
): Promise<T> {
  if (!API_URL) {
    throw new Error("Backend API URL is not configured.");
  }

  const headers = new Headers(options.headers);

  if (typeof options.body === "string") {
    headers.set("Content-Type", "application/json");
  }

  if (token) {
    headers.set("Authorization", `Bearer ${token}`);
  }

  const response = await fetch(`${API_URL}${endpoint}`, {
    ...options,
    headers
  });

  const result: ApiResponse<T> | null =
    await response.json().catch(() => null);

  if (response.status === 401 && token) {
    if (sessionStorage.getItem(TOKEN_KEY) === token) {
      sessionStorage.removeItem(TOKEN_KEY);
      window.dispatchEvent(new Event("auth:expired"));
    }
  }

  if (!response.ok || result?.success === false) {
    throw new Error(
      result?.message || `Request failed (${response.status}).`
    );
  }

  return result?.data as T;
}
