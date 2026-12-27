import { useState } from "react";
import { useERP } from "../../../hooks/useERP";
import PageHeader from "../../../components/common/PageHeader";
import SearchBar from "../../../components/common/SearchBar";
import DataTable from "../../../components/common/DataTable";
import Select from "../../../components/ui/Select";
import Badge from "../../../components/ui/Badge";
import { formatCurrency } from "../../../utils/formatCurrency";
export default function CurrentStockPage() {
  const { store } = useERP();
  const [search, setSearch] = useState("");
  const [category, setCategory] = useState("");
  const [status, setStatus] = useState("");
  const products = store.products.filter(
    (p) =>
      (!category || p.categoryId === category) &&
      (!status || (status === "available" ? p.stock > 0 : p.stock === 0)) &&
      (p.code + " " + p.name).toLowerCase().includes(search.toLowerCase()),
  );
  return (
    <>
      <PageHeader
        title="Current stock"
        subtitle="Stock is changed only by completed purchases and sales."
      />
      <section className="panel">
        <div className="filter-grid">
          <SearchBar value={search} onChange={setSearch} />
          <Select
            label="Category"
            placeholder="All categories"
            options={store.categories.map((c) => ({
              value: c.id,
              label: c.name,
            }))}
            value={category}
            onChange={(e) => setCategory(e.target.value)}
          />
          <Select
            label="Stock status"
            placeholder="All"
            options={[
              { value: "available", label: "In stock" },
              { value: "empty", label: "Out of stock" },
            ]}
            value={status}
            onChange={(e) => setStatus(e.target.value)}
          />
        </div>
        <DataTable
          headers={[
            "Code",
            "Product",
            "Category",
            "Unit",
            "Purchase rate",
            "Selling rate",
            "Available stock",
            "Status",
          ]}
          rows={products.map((p) => [
            p.code,
            p.name,
            store.categories.find((c) => c.id === p.categoryId)?.name ?? "—",
            p.unit,
            formatCurrency(p.purchaseRate),
            formatCurrency(p.sellingRate),
            p.stock,
            <Badge tone={p.stock === 0 ? "red" : "green"}>
              {p.stock === 0 ? "Out of stock" : "In stock"}
            </Badge>,
          ])}
        />
      </section>
    </>
  );
}
