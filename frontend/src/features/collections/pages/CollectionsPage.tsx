import { useState } from "react";
import { Link } from "react-router-dom";
import { Plus, ArrowUpRight } from "lucide-react";
import { useERP } from "../../../hooks/useERP";
import PageHeader from "../../../components/common/PageHeader";
import DataTable from "../../../components/common/DataTable";
import Select from "../../../components/ui/Select";
import Input from "../../../components/ui/Input";
import { formatCurrency } from "../../../utils/formatCurrency";
import { formatDate } from "../../../utils/formatDate";
export default function CollectionsPage() {
  const { store } = useERP();
  const [customer, setCustomer] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const rows = store.collections
    .filter(
      (c) =>
        (!customer || customer === c.customerId) &&
        (!from || c.date >= from) &&
        (!to || c.date <= to),
    )
    .slice()
    .reverse();
  return (
    <>
      <PageHeader
        title="Collections"
        subtitle="Track payments received from retail customers."
        action={
          <Link className="btn btn-primary" to="/collections/new">
            <Plus size={18} /> New collection
          </Link>
        }
      />
      <section className="panel">
        <div className="filter-grid">
          <Select
            label="Customer"
            placeholder="All"
            options={store.customers.map((c) => ({
              value: c.id,
              label: c.name,
            }))}
            value={customer}
            onChange={(e) => setCustomer(e.target.value)}
          />
          <Input
            label="From date"
            type="date"
            value={from}
            onChange={(e) => setFrom(e.target.value)}
          />
          <Input
            label="To date"
            type="date"
            min={from || undefined}
            value={to}
            onChange={(e) => setTo(e.target.value)}
          />
        </div>
        <DataTable
          headers={[
            "Receipt",
            "Date",
            "Customer",
            "Payment mode",
            "Amount",
            "Details",
          ]}
          rows={rows.map((c) => [
            c.number,
            formatDate(c.date),
            store.customers.find((p) => p.id === c.customerId)?.name ?? "—",
            c.mode,
            formatCurrency(c.amount),
            <Link className="text-link" to={"/collections/" + c.id}>
              View <ArrowUpRight size={15} />
            </Link>,
          ])}
        />
      </section>
    </>
  );
}
