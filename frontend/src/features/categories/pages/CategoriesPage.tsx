import MasterPage from "../../../components/common/MasterPage";
import { useERP } from "../../../hooks/useERP";
import CategoryForm from "../components/CategoryForm";
export default function CategoriesPage() {
  const { store } = useERP();
  return (
    <MasterPage
      kind="categories"
      title="Categories"
      singular="Category"
      subtitle="Organize products by category."
      records={store.categories}
      fields={[{ key: "name", label: "Category name", maxLength: 100 }]}
      headers={["Category", "Products"]}
      cells={(r) => [
        r.name,
        store.products.filter((p) => p.categoryId === r.id).length,
      ]}
      initial={(r) => ({ name: r?.name ?? "" })}
      Editor={CategoryForm}
    />
  );
}
