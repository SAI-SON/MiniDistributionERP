import type { Store } from "../types/erp.types.ts";
import { initialStore } from "./mockData.ts";
const KEY = "distribution-erp-demo-v1";
export function loadStore(): Store {
  try {
    const raw = localStorage.getItem(KEY);
    return raw ? (JSON.parse(raw) as Store) : initialStore();
  } catch {
    return initialStore();
  }
}
export function saveStore(s: Store) {
  localStorage.setItem(KEY, JSON.stringify(s));
}
