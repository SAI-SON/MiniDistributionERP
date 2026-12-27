import type { Store } from "../../types/erp.types";
import { sumMoney } from "../../utils/calculations";
import { today } from "../../lib/store";
export function getDashboardData(store: Store) {
  const date = today();
  const days = Array.from({ length: 7 }, (_, i) => {
    const d = new Date();
    d.setDate(d.getDate() - 6 + i);
    const key = [
      d.getFullYear(),
      String(d.getMonth() + 1).padStart(2, "0"),
      String(d.getDate()).padStart(2, "0"),
    ].join("-");
    return {
      label: new Intl.DateTimeFormat("en-IN", { weekday: "short" }).format(d),
      date: key,
      amount: sumMoney(
        store.sales.filter((s) => s.date === key).map((s) => s.total),
      ),
    };
  });
  const recent = [
    ...store.purchases.map((t) => ({
      id: t.id,
      number: t.number,
      type: "Purchase",
      date: t.date,
      createdAt: t.createdAt ?? t.date,
      party: store.suppliers.find((p) => p.id === t.partyId)?.name ?? "—",
      amount: t.total,
      path: "/purchases/" + t.id,
    })),
    ...store.sales.map((t) => ({
      id: t.id,
      number: t.number,
      type: t.paymentType + " sale",
      date: t.date,
      createdAt: t.createdAt ?? t.date,
      party: store.customers.find((c) => c.id === t.partyId)?.name ?? "—",
      amount: t.total,
      path: "/sales/" + t.id,
    })),
    ...store.collections.map((c) => ({
      id: c.id,
      number: c.number,
      type: "Collection",
      date: c.date,
      createdAt: c.createdAt ?? c.date,
      party: store.customers.find((p) => p.id === c.customerId)?.name ?? "—",
      amount: c.amount,
      path: "/collections/" + c.id,
    })),
  ]
    .sort((a, b) => b.createdAt.localeCompare(a.createdAt))
    .slice(0, 8);
  return {
    sales: sumMoney(
      store.sales.filter((t) => t.date === date).map((t) => t.total),
    ),
    purchases: sumMoney(
      store.purchases.filter((t) => t.date === date).map((t) => t.total),
    ),
    outstanding: sumMoney(store.customers.map((c) => c.outstanding)),
    products: store.products.filter((p) => p.active).length,
    days,
    recent,
  };
}
