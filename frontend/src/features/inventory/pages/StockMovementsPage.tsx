import { useState } from "react";
import { useERP } from "../../../hooks/useERP";
import PageHeader from "../../../components/common/PageHeader";
import DataTable from "../../../components/common/DataTable";
import Select from "../../../components/ui/Select";
import Badge from "../../../components/ui/Badge";
import { formatDate } from "../../../utils/formatDate";
export default function StockMovementsPage() {
  const { store } = useERP();
  const [product, setProduct] = useState("");
  const [type, setType] = useState("");
  const rows = store.movements
    .filter(
      (m) =>
        (!product || m.productId === product) && (!type || m.type === type),
    )
    .slice()
    .reverse();
  return (
    <>
      <PageHeader
        title="Stock movements"
        subtitle="Complete stock IN and OUT history."
      />
      <section className="panel">
        <div className="filter-grid">
          <Select
            label="Product"
            placeholder="All products"
            options={store.products.map((p) => ({
              value: p.id,
              label: p.name,
            }))}
            value={product}
            onChange={(e) => setProduct(e.target.value)}
          />
          <Select
            label="Movement type"
            placeholder="All movements"
            options={[
              { value: "IN", label: "Stock IN" },
              { value: "OUT", label: "Stock OUT" },
            ]}
            value={type}
            onChange={(e) => setType(e.target.value)}
          />
        </div>
        <DataTable
          headers={[
            "Date",
            "Reference",
            "Product",
            "Type",
            "Quantity",
            "Before",
            "After",
          ]}
          rows={rows.map((m) => [
            formatDate(m.date),
            m.reference,
            store.products.find((p) => p.id === m.productId)?.name ?? "—",
            <Badge tone={m.type === "IN" ? "green" : "amber"}>{m.type}</Badge>,
            m.quantity,
            m.before,
            m.after,
          ])}
        />
      </section>
    </>
  );
}
