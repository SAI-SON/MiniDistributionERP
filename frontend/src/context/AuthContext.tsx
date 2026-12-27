import {
  createContext,
  useState,
  useEffect
} from "react";

import type { ReactNode } from "react";

import type {
  AuthUser,
  UserResponse
} from "../features/auth/auth.types";

import { authService } from "../features/auth/auth.service";
import { TOKEN_KEY } from "../lib/api";

interface AuthContextType {
  user: AuthUser | null;
  loading: boolean;
  login: (username: string, password: string) => Promise<void>;
  logout: () => Promise<void>;
}

export const AuthContext =
  createContext<AuthContextType | null>(null);

function mapUser(user: UserResponse): AuthUser {
  return {
    id: user.id,
    username: user.username,
    name: user.fullName || user.username,
    role: "Administrator"
  };
}

export function AuthProvider({
  children
}: {
  children: ReactNode;
}) {
  const [user, setUser] = useState<AuthUser | null>(null);

  const [loading, setLoading] = useState(
    () => Boolean(sessionStorage.getItem(TOKEN_KEY))
  );

  useEffect(() => {
    function handleExpired() {
      setUser(null);
      setLoading(false);
    }

    window.addEventListener("auth:expired", handleExpired);

    const token = sessionStorage.getItem(TOKEN_KEY);
    const controller = new AbortController();

    if (token) {
      authService
        .getCurrentUser(token, controller.signal)
        .then((currentUser) => {
          if (!controller.signal.aborted) {
            setUser(mapUser(currentUser));
          }
        })
        .catch(() => {
          if (!controller.signal.aborted) {
            sessionStorage.removeItem(TOKEN_KEY);
            setUser(null);
          }
        })
        .finally(() => {
          if (!controller.signal.aborted) {
            setLoading(false);
          }
        });
    }

    return () => {
      controller.abort();
      window.removeEventListener(
        "auth:expired",
        handleExpired
      );
    };
  }, []);

  async function login(
    username: string,
    password: string
  ) {
    const result = await authService.login({
      username,
      password
    });

    const token = result.token || result.accessToken;

    if (!token) {
      throw new Error("Authentication token not received.");
    }

    const currentUser =
      await authService.getCurrentUser(token);

    sessionStorage.setItem(TOKEN_KEY, token);

    setUser(mapUser(currentUser));
  }

  async function logout() {
    const token = sessionStorage.getItem(TOKEN_KEY);

    try {
      if (token) {
        await authService.logout(token);
      }
    } catch {
      window.alert(
        "Server logout failed. Local session will be cleared."
      );
    } finally {
      sessionStorage.removeItem(TOKEN_KEY);
      setUser(null);
    }
  }

  return (
    <AuthContext.Provider
      value={{
        user,
        loading,
        login,
        logout
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}
