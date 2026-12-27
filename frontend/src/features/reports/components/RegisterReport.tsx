import { useState } from "react";
import { useERP } from "../../../hooks/useERP";
import PageHeader from "../../../components/common/PageHeader";
import DataTable from "../../../components/common/DataTable";
import ReportFilters, { emptyFilters } from "./ReportFilters";
import { formatCurrency } from "../../../utils/formatCurrency";
import { formatDate } from "../../../utils/formatDate";
import { sumMoney } from "../../../utils/calculations";
export default function RegisterReport({
  kind,
}: {
  kind: "purchase" | "sale" | "collection";
}) {
  const { store } = useERP();
  const [f, setF] = useState(emptyFilters);
  const buying = kind === "purchase";
  const collecting = kind === "collection";
  const title = buying
    ? "Purchase register"
    : collecting
      ? "Collection register"
      : "Sales register";
  const parties = buying ? store.suppliers : store.customers;
  const records = collecting
    ? store.collections.map((c) => ({
        number: c.number,
        date: c.date,
        partyId: c.customerId,
        detail: c.mode,
        amount: c.amount,
      }))
    : (buying ? store.purchases : store.sales).map((t) => ({
        number: t.number,
        date: t.date,
        partyId: t.partyId,
        detail: buying ? t.reference : t.paymentType,
        amount: t.total,
      }));
  const rows = records.filter(
    (r) =>
      (!f.from || r.date >= f.from) &&
      (!f.to || r.date <= f.to) &&
      (!f.party || r.partyId === f.party),
  );
  return (
    <>
      <PageHeader
        title={title}
        subtitle="Filter and review completed transactions."
      />
      <section className="panel form-stack">
        <ReportFilters
          filters={f}
          onChange={setF}
          dates
          parties={parties.map((p) => ({ value: p.id, label: p.name }))}
          partyLabel={buying ? "Supplier" : "Customer"}
        />
        <DataTable
          headers={[
            "Reference",
            "Date",
            buying ? "Supplier" : "Customer",
            buying ? "Supplier invoice" : "Payment",
            "Amount",
          ]}
          rows={rows.map((r) => [
            r.number,
            formatDate(r.date),
            parties.find((p) => p.id === r.partyId)?.name ?? "—",
            r.detail,
            formatCurrency(r.amount),
          ])}
        />
        <div className="total-box">
          <span>Filtered total · {rows.length} records</span>
          <strong>{formatCurrency(sumMoney(rows.map((r) => r.amount)))}</strong>
        </div>
      </section>
    </>
  );
}
