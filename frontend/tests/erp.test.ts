import { test } from "node:test";
import assert from "node:assert/strict";
import { initialStore } from "../src/lib/mockData.ts";
import { postTransaction, postCollection, today } from "../src/lib/store.ts";
import { saveMaster, changeMasterStatus } from "../src/lib/masters.ts";
const purchase = {
  id: "purchase",
  date: today(),
  partyId: "s-1",
  reference: "SUP-INV-001",
  paymentType: "Cash" as const,
  lines: [{ productId: "p-1", quantity: 100, rate: 80 }],
};
function sale(
  id: string,
  quantity: number,
  paymentType: "Cash" | "Credit" = "Cash",
) {
  return {
    id,
    date: today(),
    partyId: "c-1",
    reference: "",
    paymentType,
    lines: [{ productId: "p-1", quantity, rate: 100 }],
  };
}
const receipt = {
  id: "receipt",
  date: today(),
  customerId: "c-1",
  amount: 1000,
  mode: "Cash" as const,
  remarks: "Partial payment",
};
test("mandatory acceptance scenario reconciles all balances", () => {
  let s = initialStore();
  assert.equal(s.products[0].stock, 0);
  s = postTransaction(s, "purchase", purchase);
  assert.equal(s.products[0].stock, 100);
  assert.equal(s.purchases[0].total, 8000);
  s = postTransaction(s, "sale", sale("cash", 20));
  assert.equal(s.products[0].stock, 80);
  assert.equal(s.customers[0].outstanding, 0);
  s = postTransaction(s, "sale", sale("credit", 30, "Credit"));
  assert.equal(s.products[0].stock, 50);
  assert.equal(s.customers[0].outstanding, 3000);
  s = postCollection(s, receipt);
  assert.equal(s.customers[0].outstanding, 2000);
  assert.equal(s.collections[0].amount, 1000);
  assert.throws(
    () => postTransaction(s, "sale", sale("bad-sale", 60)),
    /Insufficient stock/,
  );
  assert.throws(
    () => postCollection(s, { ...receipt, id: "bad-payment", amount: 3000 }),
    /exceeds/,
  );
  assert.equal(s.products[0].stock, 50);
  assert.equal(s.customers[0].outstanding, 2000);
  assert.equal(s.sales.length, 2);
  assert.equal(s.collections.length, 1);
  assert.equal(s.movements.length, 3);
  assert.equal(
    s.sales.reduce((n, t) => n + t.total, 0),
    5000,
  );
  assert.equal(JSON.parse(JSON.stringify(s)).products[0].stock, 50);
});
test("multi-line failed sale leaves original data unchanged", () => {
  const s = postTransaction(initialStore(), "purchase", purchase);
  const snapshot = JSON.stringify(s);
  assert.throws(
    () =>
      postTransaction(s, "sale", {
        ...sale("bad", 10),
        lines: [
          { productId: "p-1", quantity: 10, rate: 100 },
          { productId: "p-2", quantity: 1, rate: 70 },
        ],
      }),
    /Insufficient stock/,
  );
  assert.equal(JSON.stringify(s), snapshot);
});
test("repeated request ID does not post twice", () => {
  const s = postTransaction(initialStore(), "purchase", purchase);
  const repeated = postTransaction(s, "purchase", purchase);
  assert.equal(repeated.purchases.length, 1);
  assert.equal(repeated.products[0].stock, 100);
});
test("same product on two sale lines cannot oversell", () => {
  const s = postTransaction(initialStore(), "purchase", purchase);
  assert.throws(
    () =>
      postTransaction(s, "sale", {
        ...sale("bad", 1),
        lines: [
          { productId: "p-1", quantity: 70, rate: 100 },
          { productId: "p-1", quantity: 40, rate: 100 },
        ],
      }),
    /Insufficient stock/,
  );
  assert.equal(s.products[0].stock, 100);
});
test("master editing keeps stock and avoids duplicate codes", () => {
  let s = postTransaction(initialStore(), "purchase", purchase);
  s = saveMaster(s, "products", "p-1", {
    code: "PRD-001",
    name: "Updated soap",
    categoryId: "cat-1",
    unit: "Piece",
    purchaseRate: "80",
    sellingRate: "100",
  });
  assert.equal(s.products.find((p) => p.id === "p-1")?.stock, 100);
  assert.throws(
    () =>
      saveMaster(s, "products", undefined, {
        code: "prd-001",
        name: "Duplicate",
        categoryId: "cat-1",
        unit: "Piece",
        purchaseRate: "80",
        sellingRate: "100",
      }),
    /already exists/,
  );
  s = changeMasterStatus(s, "products", "p-1");
  assert.throws(
    () => postTransaction(s, "sale", sale("inactive", 1)),
    /active product/,
  );
});
