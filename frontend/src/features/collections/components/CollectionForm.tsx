import { useRef, useState } from "react";
import type { FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { useERP } from "../../../hooks/useERP";
import { today, uid, nextNumber, postCollection } from "../../../lib/store";
import { paymentModes } from "../../../constants/paymentTypes";
import type { Receipt } from "../collection.types";
import { formatCurrency } from "../../../utils/formatCurrency";
import Button from "../../../components/ui/Button";
import Input from "../../../components/ui/Input";
import Select from "../../../components/ui/Select";
import ErrorMessage from "../../../components/common/ErrorMessage";
export default function CollectionForm() {
  const { store, commit } = useERP();
  const navigate = useNavigate();
  const id = useRef(uid());
  const submitted = useRef(false);
  const [date, setDate] = useState(today);
  const [customerId, setCustomerId] = useState("");
  const [amount, setAmount] = useState("");
  const [mode, setMode] = useState<Receipt["mode"]>("Cash");
  const [remarks, setRemarks] = useState("");
  const [error, setError] = useState("");
  const outstanding =
    store.customers.find((c) => c.id === customerId)?.outstanding ?? 0;
  function submit(e: FormEvent) {
    e.preventDefault();
    if (submitted.current) return;
    try {
      submitted.current = true;
      commit((s) =>
        postCollection(s, {
          id: id.current,
          date,
          customerId,
          amount: Number(amount),
          mode,
          remarks,
        }),
      );
      navigate("/collections/" + id.current, { replace: true });
    } catch (err) {
      submitted.current = false;
      setError(err instanceof Error ? err.message : "Collection failed.");
    }
  }
  return (
    <form className="panel form-stack" onSubmit={submit}>
      <ErrorMessage message={error} />
      <div className="form-grid">
        <Input
          label="Receipt number"
          value={nextNumber("REC", store.collections.length)}
          readOnly
        />
        <Input
          label="Collection date"
          type="date"
          max={today()}
          required
          value={date}
          onChange={(e) => setDate(e.target.value)}
        />
        <Select
          label="Customer"
          required
          placeholder="Select customer"
          options={store.customers
            .filter((c) => c.outstanding > 0)
            .map((c) => ({
              value: c.id,
              label: c.name + (c.active ? "" : " (Inactive)"),
            }))}
          value={customerId}
          onChange={(e) => setCustomerId(e.target.value)}
        />
        <Input
          label="Current outstanding"
          value={formatCurrency(outstanding)}
          readOnly
        />
        <Input
          label="Collection amount (₹)"
          type="number"
          min="0.01"
          step="0.01"
          required
          value={amount}
          onChange={(e) => setAmount(e.target.value)}
        />
        <Select
          label="Payment mode"
          options={paymentModes.map((p) => ({ value: p, label: p }))}
          value={mode}
          onChange={(e) => setMode(e.target.value as Receipt["mode"])}
        />
      </div>
      <label className="field">
        <span>Remarks</span>
        <textarea
          rows={3}
          maxLength={300}
          value={remarks}
          onChange={(e) => setRemarks(e.target.value)}
          placeholder="Optional notes"
        />
      </label>
      <div className="total-box">
        <span>Remaining outstanding</span>
        <strong>
          {formatCurrency(Math.max(0, outstanding - Number(amount || 0)))}
        </strong>
      </div>
      <div className="form-actions">
        <Button variant="secondary" onClick={() => navigate("/collections")}>
          Cancel
        </Button>
        <Button type="submit">Complete collection</Button>
      </div>
    </form>
  );
}
