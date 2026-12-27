import MasterPage from "../../../components/common/MasterPage";
import { useERP } from "../../../hooks/useERP";
import { formatCurrency } from "../../../utils/formatCurrency";
import CustomerForm from "../components/CustomerForm";
export default function CustomersPage() {
  const { store } = useERP();
  return (
    <MasterPage
      kind="customers"
      title="Customers"
      singular="Customer"
      subtitle="Maintain retailer details and outstanding balances."
      records={store.customers}
      fields={[
        { key: "code", label: "Customer code", maxLength: 30 },
        { key: "name", label: "Shop name" },
        { key: "contact", label: "Contact person" },
        { key: "mobile", label: "Mobile number", type: "tel" },
        { key: "address", label: "Address", maxLength: 300 },
      ]}
      headers={[
        "Code",
        "Shop name",
        "Contact",
        "Mobile",
        "Address",
        "Outstanding",
      ]}
      cells={(r) => [
        r.code,
        r.name,
        r.contact,
        r.mobile || "—",
        r.address,
        formatCurrency(r.outstanding),
      ]}
      initial={(r) => ({
        code: r?.code ?? "",
        name: r?.name ?? "",
        contact: r?.contact ?? "",
        mobile: r?.mobile ?? "",
        address: r?.address ?? "",
      })}
      Editor={CustomerForm}
    />
  );
}
