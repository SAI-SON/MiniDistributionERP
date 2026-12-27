import { createContext, useState } from "react";
import type { ReactNode } from "react";
import type { DemoUser } from "../features/auth/auth.types";
type AuthState = {
  user: DemoUser | null;
  login: () => void;
  logout: () => void;
};
export const AuthContext = createContext<AuthState | null>(null);
const KEY = "distribution-erp-demo-session";
export function AuthProvider({ children }: { children: ReactNode }) {
  // Demo session only. No credentials, tokens or real authentication.
  const [user, setUser] = useState<DemoUser | null>(() =>
    sessionStorage.getItem(KEY) === "yes"
      ? { name: "Administrator", role: "Administrator" }
      : null,
  );
  function login() {
    sessionStorage.setItem(KEY, "yes");
    setUser({ name: "Administrator", role: "Administrator" });
  }
  function logout() {
    sessionStorage.removeItem(KEY);
    setUser(null);
  }
  return (
    <AuthContext.Provider value={{ user, login, logout }}>
      {children}
    </AuthContext.Provider>
  );
}
