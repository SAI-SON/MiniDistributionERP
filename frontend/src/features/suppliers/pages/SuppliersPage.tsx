import MasterPage from "../../../components/common/MasterPage";
import { useERP } from "../../../hooks/useERP";
import SupplierForm from "../components/SupplierForm";
export default function SuppliersPage() {
  const { store } = useERP();
  return (
    <MasterPage
      kind="suppliers"
      title="Suppliers"
      singular="Supplier"
      subtitle="Manage the businesses that supply your products."
      records={store.suppliers}
      fields={[
        { key: "code", label: "Supplier code", maxLength: 30 },
        { key: "name", label: "Supplier name" },
        { key: "mobile", label: "Mobile number", type: "tel" },
        { key: "address", label: "Address", maxLength: 300 },
      ]}
      headers={["Code", "Supplier name", "Mobile", "Address"]}
      cells={(r) => [r.code, r.name, r.mobile || "—", r.address]}
      initial={(r) => ({
        code: r?.code ?? "",
        name: r?.name ?? "",
        mobile: r?.mobile ?? "",
        address: r?.address ?? "",
      })}
      Editor={SupplierForm}
    />
  );
}
