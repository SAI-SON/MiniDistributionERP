import type { Store } from "../types/erp.types";
import type { FormValues, MasterKey } from "../types/common.types";
import { uid, round } from "./store.ts";
function required(v: string | undefined, label: string, max = 100) {
  const clean = v?.trim() ?? "";
  if (!clean) throw Error(label + " is required.");
  if (clean.length > max) throw Error(label + " is too long.");
  return clean;
}
function rate(v: string | undefined) {
  const n = Number(v);
  if (
    !v?.trim() ||
    !Number.isFinite(n) ||
    n < 0 ||
    n > 999999999 ||
    round(n) !== n
  )
    throw Error("Enter a non-negative rate with up to two decimal places.");
  return n;
}
export function saveMaster(
  store: Store,
  kind: MasterKey,
  id: string | undefined,
  values: FormValues,
): Store {
  const next = structuredClone(store);
  const existing = next[kind].find((x) => x.id === id);
  if (id && !existing) throw Error("Record no longer exists.");
  const name = required(
    values.name,
    kind === "customers" ? "Shop name" : "Name",
  );
  const recordId = id ?? uid();
  const active = existing?.active ?? true;
  if (kind === "categories") {
    if (
      next.categories.some(
        (c) => c.id !== id && c.name.toLowerCase() === name.toLowerCase(),
      )
    )
      throw Error("Category name already exists.");
    next.categories = next.categories
      .filter((c) => c.id !== id)
      .concat({ id: recordId, name, active });
  } else {
    const code = required(values.code, "Code", 30).toUpperCase();
    if (
      next[kind].some(
        (x) => x.id !== id && x.code.toLowerCase() === code.toLowerCase(),
      )
    )
      throw Error("Code already exists.");
    if (kind === "products") {
      const previous = next.products.find((p) => p.id === id);
      const categoryId = required(values.categoryId, "Category");
      if (
        !next.categories.some(
          (c) =>
            c.id === categoryId &&
            (c.active || previous?.categoryId === categoryId),
        )
      )
        throw Error("Select an active category.");
      next.products = next.products
        .filter((p) => p.id !== id)
        .concat({
          id: recordId,
          code,
          name,
          categoryId,
          unit: required(values.unit, "Unit", 30),
          purchaseRate: rate(values.purchaseRate),
          sellingRate: rate(values.sellingRate),
          stock: previous?.stock ?? 0,
          active,
        });
    } else {
      const mobile = required(values.mobile, "Mobile", 20);
      if (!/^[+0-9 ()-]{7,20}$/.test(mobile))
        throw Error("Enter a valid phone number.");
      const address = required(values.address, "Address", 300);
      if (kind === "suppliers")
        next.suppliers = next.suppliers
          .filter((x) => x.id !== id)
          .concat({ id: recordId, code, name, mobile, address, active });
      else {
        const old = next.customers.find((c) => c.id === id);
        next.customers = next.customers
          .filter((c) => c.id !== id)
          .concat({
            id: recordId,
            code,
            name,
            contact: required(values.contact, "Contact name"),
            mobile,
            address,
            outstanding: old?.outstanding ?? 0,
            active,
          });
      }
    }
  }
  return next;
}
export function changeMasterStatus(
  store: Store,
  kind: MasterKey,
  id: string,
): Store {
  const next = structuredClone(store);
  const row = next[kind].find((x) => x.id === id);
  if (!row) throw Error("Record no longer exists.");
  // History remains accessible after deactivation.
  row.active = !row.active;
  return next;
}
