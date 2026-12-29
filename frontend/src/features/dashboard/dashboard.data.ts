import type { Store } from "../../types/erp.types";
import { sumMoney } from "../../utils/calculations";
import { today } from "../../lib/store";

export type DashboardPeriod = "today" | "7d" | "month" | "all";

function formatDateKey(d: Date): string {
  return [
    d.getFullYear(),
    String(d.getMonth() + 1).padStart(2, "0"),
    String(d.getDate()).padStart(2, "0"),
  ].join("-");
}

function getPeriodBounds(period: DashboardPeriod, store: Store) {
  const endStr = today();
  const end = new Date(endStr + "T00:00:00");

  if (period === "today") {
    return { fromDate: endStr, toDate: endStr };
  }

  if (period === "7d") {
    const start = new Date(end);
    start.setDate(start.getDate() - 6);
    return { fromDate: formatDateKey(start), toDate: endStr };
  }

  if (period === "month") {
    const start = new Date(end.getFullYear(), end.getMonth(), 1);
    return { fromDate: formatDateKey(start), toDate: endStr };
  }

  // "all": earliest transaction date or last 30 days
  const allDates = [
    ...store.sales.map((s) => s.date),
    ...store.purchases.map((p) => p.date),
    ...store.collections.map((c) => c.date),
  ].sort();

  const fallback = new Date(end);
  fallback.setDate(fallback.getDate() - 29);

  return {
    fromDate: allDates[0] ?? formatDateKey(fallback),
    toDate: endStr,
  };
}

export interface DashboardAnalyticsView {
  fromDate: string;
  toDate: string;
  metrics: {
    totalSales: number;
    totalPurchases: number;
    totalCollections: number;
    cashSales: number;
    creditSales: number;
    outstanding: number;
    activeProducts: number;
    outOfStock: number;
  };
  dailyAnalytics: {
    date: string;
    sales: number;
    purchases: number;
    collections: number;
  }[];
  topProducts: {
    id: string;
    name: string;
    quantity: number;
    unit: string;
    amount: number;
  }[];
  categorySales: { name: string; amount: number }[];
  topSuppliers: { name: string; amount: number }[];
  outstandingCustomers: { id: string; name: string; outstanding: number }[];
  recent: {
    id: string;
    number: string;
    type: string;
    date: string;
    createdAt: string;
    party: string;
    amount: number;
    path: string;
  }[];
}

export function getDashboardData(
  store: Store,
  period: DashboardPeriod = "7d",
): DashboardAnalyticsView {
  const { fromDate, toDate } = getPeriodBounds(period, store);

  const inRange = (d: string) => d >= fromDate && d <= toDate;

  const sales = store.sales.filter((s) => inRange(s.date));
  const purchases = store.purchases.filter((p) => inRange(p.date));
  const collections = store.collections.filter((c) => inRange(c.date));

  const totalSales = sumMoney(sales.map((s) => s.total));
  const totalPurchases = sumMoney(purchases.map((p) => p.total));
  const totalCollections = sumMoney(collections.map((c) => c.amount));
  const cashSales = sumMoney(
    sales.filter((s) => s.paymentType === "Cash").map((s) => s.total),
  );
  const creditSales = sumMoney(
    sales.filter((s) => s.paymentType === "Credit").map((s) => s.total),
  );

  // Build daily series between fromDate and toDate
  const dailyAnalytics: DashboardAnalyticsView["dailyAnalytics"] = [];
  const cursor = new Date(fromDate + "T00:00:00");
  const end = new Date(toDate + "T00:00:00");

  while (cursor <= end) {
    const key = formatDateKey(cursor);
    dailyAnalytics.push({
      date: key,
      sales: sumMoney(sales.filter((s) => s.date === key).map((s) => s.total)),
      purchases: sumMoney(
        purchases.filter((p) => p.date === key).map((p) => p.total),
      ),
      collections: sumMoney(
        collections.filter((c) => c.date === key).map((c) => c.amount),
      ),
    });
    cursor.setDate(cursor.getDate() + 1);
  }

  // Top products & Category sales
  const productMap = new Map(store.products.map((p) => [p.id, p]));
  const categoryMap = new Map(store.categories.map((c) => [c.id, c.name]));

  const productTotals = new Map<
    string,
    { id: string; name: string; quantity: number; unit: string; amount: number }
  >();
  const categoryTotals = new Map<string, number>();

  for (const sale of sales) {
    for (const line of sale.lines) {
      const prod = productMap.get(line.productId);
      const lineAmount = line.quantity * line.rate;
      const prodName = prod?.name ?? "Unknown";
      const prodUnit = prod?.unit ?? "";

      const existing = productTotals.get(line.productId) ?? {
        id: line.productId,
        name: prodName,
        quantity: 0,
        unit: prodUnit,
        amount: 0,
      };
      existing.quantity += line.quantity;
      existing.amount += lineAmount;
      productTotals.set(line.productId, existing);

      const catName = prod
        ? (categoryMap.get(prod.categoryId) ?? "Uncategorized")
        : "Uncategorized";
      categoryTotals.set(
        catName,
        (categoryTotals.get(catName) ?? 0) + lineAmount,
      );
    }
  }

  const topProducts = Array.from(productTotals.values())
    .sort((a, b) => b.amount - a.amount)
    .slice(0, 6);

  const categorySales = Array.from(categoryTotals.entries())
    .map(([name, amount]) => ({ name, amount }))
    .sort((a, b) => b.amount - a.amount)
    .slice(0, 6);

  // Top suppliers
  const supplierMap = new Map(store.suppliers.map((s) => [s.id, s.name]));
  const supplierTotals = new Map<string, number>();
  for (const p of purchases) {
    const name = supplierMap.get(p.partyId) ?? "Unknown";
    supplierTotals.set(name, (supplierTotals.get(name) ?? 0) + p.total);
  }
  const topSuppliers = Array.from(supplierTotals.entries())
    .map(([name, amount]) => ({ name, amount }))
    .sort((a, b) => b.amount - a.amount)
    .slice(0, 6);

  // Outstanding customers
  const outstandingCustomers = store.customers
    .filter((c) => c.outstanding > 0)
    .sort((a, b) => b.outstanding - a.outstanding)
    .slice(0, 6)
    .map((c) => ({
      id: c.id,
      name: c.name,
      outstanding: c.outstanding,
    }));

  // Recent transactions
  const recent = [
    ...store.purchases.map((t) => ({
      id: t.id,
      number: t.number,
      type: "Purchase",
      date: t.date,
      createdAt: t.createdAt ?? t.date,
      party: supplierMap.get(t.partyId) ?? "—",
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

  const activeProductsList = store.products.filter((p) => p.active);

  return {
    fromDate,
    toDate,
    metrics: {
      totalSales,
      totalPurchases,
      totalCollections,
      cashSales,
      creditSales,
      outstanding: sumMoney(store.customers.map((c) => c.outstanding)),
      activeProducts: activeProductsList.length,
      outOfStock: activeProductsList.filter((p) => p.stock === 0).length,
    },
    dailyAnalytics,
    topProducts,
    categorySales,
    topSuppliers,
    outstandingCustomers,
    recent,
  };
}
