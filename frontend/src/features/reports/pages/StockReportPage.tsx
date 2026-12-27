import { useState } from "react";
import { useERP } from "../../../hooks/useERP";
import ReportFilters, { emptyFilters } from "../components/ReportFilters";
import PageHeader from "../../../components/common/PageHeader";
import DataTable from "../../../components/common/DataTable";
export default function StockReportPage() {
  const { store } = useERP();
  const [f, setF] = useState(emptyFilters);
  const rows = store.products.filter(
    (p) =>
      (!f.category || p.categoryId === f.category) &&
      (!f.product || p.id === f.product),
  );
  return (
    <>
      <PageHeader
        title="Current stock report"
        subtitle="Filter available stock by category and product."
      />
      <section className="panel">
        <ReportFilters
          filters={f}
          onChange={setF}
          categories={store.categories.map((c) => ({
            value: c.id,
            label: c.name,
          }))}
          products={store.products
            .filter((p) => !f.category || p.categoryId === f.category)
            .map((p) => ({ value: p.id, label: p.name }))}
        />
        <DataTable
          headers={["Product code", "Product", "Category", "Unit", "Stock"]}
          rows={rows.map((p) => [
            p.code,
            p.name,
            store.categories.find((c) => c.id === p.categoryId)?.name ?? "—",
            p.unit,
            p.stock,
          ])}
        />
      </section>
    </>
  );
}
