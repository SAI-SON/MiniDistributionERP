import { useContext } from "react";
import { ERPContext } from "../context/ERPContext";
export function useERP() {
  const context = useContext(ERPContext);
  if (!context) throw new Error("ERPProvider is missing.");
  return context;
}
