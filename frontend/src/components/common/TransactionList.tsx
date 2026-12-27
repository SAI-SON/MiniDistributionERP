import { useState } from "react";
import { Link } from "react-router-dom";
import { Plus, ArrowUpRight } from "lucide-react";
import { useERP } from "../../hooks/useERP";
import { formatCurrency } from "../../utils/formatCurrency";
import { formatDate } from "../../utils/formatDate";
import PageHeader from "./PageHeader";
import DataTable from "./DataTable";
import SearchBar from "./SearchBar";
import Badge from "../ui/Badge";
import Input from "../ui/Input";
import Select from "../ui/Select";
export default function TransactionList({
  kind,
}: {
  kind: "purchase" | "sale";
}) {
  const { store } = useERP();
  const buying = kind === "purchase";
  const title = buying ? "Purchases" : "Sales";
  const base = buying ? "/purchases" : "/sales";
  const data = buying ? store.purchases : store.sales;
  const parties = buying ? store.suppliers : store.customers;
  const [search, setSearch] = useState("");
  const [party, setParty] = useState("");
  const [from, setFrom] = useState("");
  const [to, setTo] = useState("");
  const rows = data
    .filter(
      (t) =>
        (!party || t.partyId === party) &&
        (!from || t.date >= from) &&
        (!to || t.date <= to) &&
        [t.number, t.reference, parties.find((p) => p.id === t.partyId)?.name]
          .join(" ")
          .toLowerCase()
          .includes(search.toLowerCase()),
    )
    .slice()
    .reverse();
  return (
    <>
      <PageHeader
        title={title}
        subtitle={
          buying
            ? "Record stock purchases and view purchase history."
            : "Manage cash and credit sales."
        }
        action={
          <Link className="btn btn-primary" to={base + "/new"}>
            <Plus size={18} /> New {kind}
          </Link>
        }
      />
      <section className="panel">
        <div className="filter-grid">
          <SearchBar value={search} onChange={setSearch} />
          <Select
            label={buying ? "Supplier" : "Customer"}
            placeholder="All"
            options={parties.map((p) => ({ value: p.id, label: p.name }))}
            value={party}
            onChange={(e) => setParty(e.target.value)}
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
            "Reference",
            "Date",
            buying ? "Supplier" : "Customer",
            buying ? "Supplier invoice" : "Payment",
            "Amount",
            "Status",
            "Details",
          ]}
          rows={rows.map((t) => [
            t.number,
            formatDate(t.date),
            parties.find((p) => p.id === t.partyId)?.name ?? "—",
            buying ? t.reference : t.paymentType,
            formatCurrency(t.total),
            <Badge>Completed</Badge>,
            <Link className="text-link" to={base + "/" + t.id}>
              View <ArrowUpRight size={15} />
            </Link>,
          ])}
        />
      </section>
    </>
  );
}
