import type { Store } from "../types/erp.types.ts";
import type {
  Line,
  Transaction,
} from "../features/purchases/purchase.types.ts";
import type { Receipt } from "../features/collections/collection.types.ts";
export type { Store, Line, Transaction, Receipt };
export const uid = () => crypto.randomUUID();
export const today = () => {
  const d = new Date();
  return [
    d.getFullYear(),
    String(d.getMonth() + 1).padStart(2, "0"),
    String(d.getDate()).padStart(2, "0"),
  ].join("-");
};
export { roundMoney as round, sumMoney as sum } from "../utils/calculations.ts";
import { roundMoney as round, sumMoney as sum } from "../utils/calculations.ts";
export const lineTotal = (l: Line) => round(l.quantity * l.rate);
export const nextNumber = (prefix: string, count: number) =>
  prefix + "-" + String(count + 1).padStart(5, "0");
function validateDate(date: string) {
  if (
    !/^\d{4}-\d{2}-\d{2}$/.test(date) ||
    !Number.isFinite(Date.parse(date)) ||
    date > today()
  )
    throw Error("Select a valid date no later than today.");
}
export function postTransaction(
  store: Store,
  kind: "purchase" | "sale",
  input: {
    id: string;
    date: string;
    partyId: string;
    reference: string;
    paymentType: "Cash" | "Credit";
    lines: Line[];
  },
): Store {
  const records = kind === "purchase" ? store.purchases : store.sales;
  if (records.some((t) => t.id === input.id)) return store;
  validateDate(input.date);
  const party = (kind === "purchase" ? store.suppliers : store.customers).find(
    (p) => p.id === input.partyId && p.active,
  );
  if (!party)
    throw Error(
      "Select an active " + (kind === "purchase" ? "supplier." : "customer."),
    );
  if (kind === "purchase" && !input.reference.trim())
    throw Error("Supplier invoice reference is required.");
  if (kind === "sale" && !["Cash", "Credit"].includes(input.paymentType))
    throw Error("Choose a valid payment type.");
  if (!input.lines.length) throw Error("Add at least one product.");
  const s = structuredClone(store);
  const number = nextNumber(
    kind === "purchase" ? "PUR" : "INV",
    records.length,
  );
  for (const l of input.lines) {
    if (!Number.isSafeInteger(l.quantity) || l.quantity <= 0)
      throw Error("Quantity must be a positive whole number.");
    if (!Number.isFinite(l.rate) || l.rate < 0 || round(l.rate) !== l.rate)
      throw Error("Enter a valid rate with at most two decimal places.");
    const p = s.products.find(
      (p) =>
        p.id === l.productId &&
        p.active &&
        s.categories.some((c) => c.id === p.categoryId && c.active),
    );
    if (!p) throw Error("Select an active product in every row.");
    const after = p.stock + (kind === "purchase" ? l.quantity : -l.quantity);
    if (after < 0)
      throw Error(
        "Insufficient stock for " + p.name + ". Available: " + p.stock,
      );
    if (!Number.isSafeInteger(after))
      throw Error("Stock quantity is too large.");
    s.movements.push({
      id: uid(),
      date: input.date,
      productId: p.id,
      reference: number,
      type: kind === "purchase" ? "IN" : "OUT",
      quantity: l.quantity,
      before: p.stock,
      after,
    });
    p.stock = after;
  }
  const total = sum(input.lines.map(lineTotal));
  if (!Number.isFinite(total) || total > 999999999999)
    throw Error("Transaction amount is too large.");
  const tx: Transaction = {
    id: input.id,
    number,
    date: input.date,
    partyId: input.partyId,
    reference: input.reference.trim(),
    paymentType: kind === "purchase" ? "" : input.paymentType,
    lines: structuredClone(input.lines),
    total,
    createdAt: new Date().toISOString(),
  };
  if (kind === "purchase") s.purchases.push(tx);
  else {
    s.sales.push(tx);
    if (input.paymentType === "Credit") {
      const customer = s.customers.find((c) => c.id === input.partyId)!;
      customer.outstanding = round(customer.outstanding + total);
    }
  }
  return s;
}
export function postCollection(
  store: Store,
  input: Omit<
    Receipt,
    "number" | "createdAt" | "outstandingBefore" | "outstandingAfter"
  >,
): Store {
  if (store.collections.some((c) => c.id === input.id)) return store;
  validateDate(input.date);
  const s = structuredClone(store);
  const customer = s.customers.find((c) => c.id === input.customerId);
  if (!customer) throw Error("Select a customer.");
  if (!["Cash", "UPI", "Bank Transfer"].includes(input.mode))
    throw Error("Choose a valid payment mode.");
  if (
    !Number.isFinite(input.amount) ||
    input.amount <= 0 ||
    round(input.amount) !== input.amount
  )
    throw Error("Enter a positive amount with at most two decimal places.");
  if (input.amount > customer.outstanding)
    throw Error("Collection exceeds outstanding balance.");
  const outstandingBefore = customer.outstanding;
  customer.outstanding = round(customer.outstanding - input.amount);
  s.collections.push({
    ...input,
    number: nextNumber("REC", s.collections.length),
    createdAt: new Date().toISOString(),
    outstandingBefore,
    outstandingAfter: customer.outstanding,
  });
  return s;
}
