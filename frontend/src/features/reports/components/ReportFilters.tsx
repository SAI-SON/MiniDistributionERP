import Input from "../../../components/ui/Input";
import Select from "../../../components/ui/Select";
export type Filters = {
  from: string;
  to: string;
  party: string;
  product: string;
  category: string;
};
export const emptyFilters: Filters = {
  from: "",
  to: "",
  party: "",
  product: "",
  category: "",
};
export default function ReportFilters({
  filters,
  onChange,
  dates,
  partyLabel,
  parties,
  categories,
  products,
}: {
  filters: Filters;
  onChange: (value: Filters) => void;
  dates?: boolean;
  partyLabel?: string;
  parties?: { value: string; label: string }[];
  categories?: { value: string; label: string }[];
  products?: { value: string; label: string }[];
}) {
  const set = (key: keyof Filters, value: string) =>
    onChange({ ...filters, [key]: value });
  return (
    <div className="filter-grid">
      {dates && (
        <>
          <Input
            label="From date"
            type="date"
            value={filters.from}
            onChange={(e) => set("from", e.target.value)}
          />
          <Input
            label="To date"
            type="date"
            min={filters.from || undefined}
            value={filters.to}
            onChange={(e) => set("to", e.target.value)}
          />
        </>
      )}
      {parties && (
        <Select
          label={partyLabel ?? "Customer"}
          placeholder="All"
          options={parties}
          value={filters.party}
          onChange={(e) => set("party", e.target.value)}
        />
      )}
      {categories && (
        <Select
          label="Category"
          placeholder="All"
          options={categories}
          value={filters.category}
          onChange={(e) =>
            onChange({ ...filters, category: e.target.value, product: "" })
          }
        />
      )}
      {products && (
        <Select
          label="Product"
          placeholder="All"
          options={products}
          value={filters.product}
          onChange={(e) => set("product", e.target.value)}
        />
      )}
    </div>
  );
}
