import { useRef, useState } from "react";
import type { ComponentType, FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { useERP } from "../../hooks/useERP";
import {
  today,
  uid,
  sum,
  lineTotal,
  nextNumber,
  postTransaction,
} from "../../lib/store";
import type { Line } from "../../features/purchases/purchase.types";
import type { PaymentType } from "../../features/sales/sales.types";
import { paymentTypes } from "../../constants/paymentTypes";
import { formatCurrency } from "../../utils/formatCurrency";
import Button from "../ui/Button";
import Input from "../ui/Input";
import Select from "../ui/Select";
import ErrorMessage from "./ErrorMessage";
export type ItemsProps = { lines: Line[]; onChange: (lines: Line[]) => void };
export default function TransactionForm({
  kind,
  Items,
}: {
  kind: "purchase" | "sale";
  Items: ComponentType<ItemsProps>;
}) {
  const { store, commit } = useERP();
  const navigate = useNavigate();
  const id = useRef(uid());
  const submitted = useRef(false);
  const [date, setDate] = useState(today);
  const [partyId, setPartyId] = useState("");
  const [reference, setReference] = useState("");
  const [paymentType, setPaymentType] = useState<PaymentType>("Cash");
  const [lines, setLines] = useState<Line[]>([
    { productId: "", quantity: 1, rate: 0 },
  ]);
  const [error, setError] = useState("");
  const buying = kind === "purchase";
  const records = buying ? store.purchases : store.sales;
  const base = buying ? "/purchases" : "/sales";
  const parties = (buying ? store.suppliers : store.customers).filter(
    (p) => p.active,
  );
  const total = sum(lines.map(lineTotal));
  function save(e: FormEvent) {
    e.preventDefault();
    if (submitted.current) return;
    try {
      submitted.current = true;
      commit((s) =>
        postTransaction(s, kind, {
          id: id.current,
          date,
          partyId,
          reference,
          paymentType,
          lines,
        }),
      );
      navigate(base + "/" + id.current, { replace: true });
    } catch (err) {
      submitted.current = false;
      setError(
        err instanceof Error ? err.message : "Unable to complete transaction.",
      );
    }
  }
  return (
    <form className="panel form-stack" onSubmit={save}>
      <ErrorMessage message={error} />
      <div className="form-grid">
        <Input
          label={buying ? "Purchase number" : "Invoice number"}
          value={nextNumber(buying ? "PUR" : "INV", records.length)}
          readOnly
        />
        <Input
          label="Date"
          type="date"
          max={today()}
          required
          value={date}
          onChange={(e) => setDate(e.target.value)}
        />
        <Select
          label={buying ? "Supplier" : "Customer"}
          required
          placeholder="Select…"
          options={parties.map((p) => ({ value: p.id, label: p.name }))}
          value={partyId}
          onChange={(e) => setPartyId(e.target.value)}
        />
        {buying ? (
          <Input
            label="Supplier invoice reference"
            required
            maxLength={100}
            value={reference}
            onChange={(e) => setReference(e.target.value)}
          />
        ) : (
          <Select
            label="Payment type"
            options={paymentTypes.map((v) => ({ value: v, label: v }))}
            value={paymentType}
            onChange={(e) => setPaymentType(e.target.value as PaymentType)}
          />
        )}
      </div>
      <Items lines={lines} onChange={setLines} />
      <div className="total-box">
        <span>{buying ? "Purchase total" : "Invoice total"}</span>
        <strong>{formatCurrency(Number.isFinite(total) ? total : 0)}</strong>
      </div>
      <p className="helper-text">
        Completed transactions cannot be edited or deleted.
      </p>
      <div className="form-actions">
        <Button variant="secondary" onClick={() => navigate(base)}>
          Cancel
        </Button>
        <Button type="submit">Complete {kind}</Button>
      </div>
    </form>
  );
}
