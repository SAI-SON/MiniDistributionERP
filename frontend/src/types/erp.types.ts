import type { Category } from "../features/categories/category.types";
import type { Product } from "../features/products/product.types";
import type { Supplier } from "../features/suppliers/supplier.types";
import type { Customer } from "../features/customers/customer.types";
import type { Transaction } from "../features/purchases/purchase.types";
import type { Receipt } from "../features/collections/collection.types";
import type { Movement } from "../features/inventory/inventory.types";
export type Store = {
  categories: Category[];
  products: Product[];
  suppliers: Supplier[];
  customers: Customer[];
  purchases: Transaction[];
  sales: Transaction[];
  collections: Receipt[];
  movements: Movement[];
};
