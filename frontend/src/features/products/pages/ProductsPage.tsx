import MasterPage from "../../../components/common/MasterPage";
import { useERP } from "../../../hooks/useERP";
import { units } from "../../../constants/paymentTypes";
import { formatCurrency } from "../../../utils/formatCurrency";
import ProductForm from "../components/ProductForm";
export default function ProductsPage() {
  const { store } = useERP();
  return (
    <MasterPage
      kind="products"
      title="Products"
      singular="Product"
      subtitle="Manage product information, prices and stock visibility."
      records={store.products}
      fields={[
        { key: "code", label: "Product code", maxLength: 30 },
        { key: "name", label: "Product name", maxLength: 100 },
        {
          key: "categoryId",
          label: "Category",
          type: "select",
          options: store.categories.map((c) => ({
            value: c.id,
            label: c.name + (c.active ? "" : " (Inactive)"),
          })),
        },
        {
          key: "unit",
          label: "Unit",
          type: "select",
          options: units.map((u) => ({ value: u, label: u })),
        },
        { key: "purchaseRate", label: "Purchase rate (₹)", type: "number" },
        { key: "sellingRate", label: "Selling rate (₹)", type: "number" },
      ]}
      headers={[
        "Code",
        "Product",
        "Category",
        "Unit",
        "Purchase rate",
        "Selling rate",
        "Stock",
      ]}
      cells={(r) => [
        r.code,
        r.name,
        store.categories.find((c) => c.id === r.categoryId)?.name ?? "—",
        r.unit,
        formatCurrency(r.purchaseRate),
        formatCurrency(r.sellingRate),
        r.stock,
      ]}
      initial={(r) => ({
        code: r?.code ?? "",
        name: r?.name ?? "",
        categoryId: r?.categoryId ?? "",
        unit: r?.unit ?? "",
        purchaseRate: String(r?.purchaseRate ?? ""),
        sellingRate: String(r?.sellingRate ?? ""),
      })}
      Editor={ProductForm}
    />
  );
}
