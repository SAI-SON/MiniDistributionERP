import { createContext, useState } from "react";
import type { ReactNode } from "react";
import { loadStore, saveStore } from "../lib/storage";
import type { Store } from "../types/erp.types";
type ERPContextType = {
  store: Store;
  commit: (change: (current: Store) => Store) => void;
};
export const ERPContext = createContext<ERPContextType | null>(null);
export function ERPProvider({ children }: { children: ReactNode }) {
  const [store, setStore] = useState(loadStore);
  function commit(change: (current: Store) => Store) {
    // All operations are synchronous in this single-tab mock application.
    const next = change(loadStore());
    saveStore(next);
    setStore(next);
  }
  return (
    <ERPContext.Provider value={{ store, commit }}>
      {children}
    </ERPContext.Provider>
  );
}
