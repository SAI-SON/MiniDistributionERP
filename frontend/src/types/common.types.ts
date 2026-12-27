export type MasterKey = "categories" | "products" | "suppliers" | "customers";
export type MasterField = {
  key: string;
  label: string;
  type?: "text" | "number" | "select" | "tel";
  options?: { value: string; label: string }[];
  required?: boolean;
  maxLength?: number;
};
export type FormValues = Record<string, string>;
