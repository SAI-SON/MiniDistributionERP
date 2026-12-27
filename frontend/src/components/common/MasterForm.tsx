import { useState } from "react";
import type { FormEvent } from "react";
import type { FormValues, MasterField } from "../../types/common.types";
import Button from "../ui/Button";
import Input from "../ui/Input";
import Select from "../ui/Select";
import ErrorMessage from "./ErrorMessage";
export default function MasterForm({
  fields,
  initial,
  onSave,
  onCancel,
}: {
  fields: MasterField[];
  initial: FormValues;
  onSave: (values: FormValues) => void;
  onCancel: () => void;
}) {
  const [values, setValues] = useState(initial);
  const [error, setError] = useState("");
  function submit(e: FormEvent) {
    e.preventDefault();
    try {
      onSave(values);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Could not save record.");
    }
  }
  function update(key: string, value: string) {
    setValues((prev) => ({ ...prev, [key]: value }));
    setError("");
  }
  return (
    <form onSubmit={submit} className="form-stack">
      <ErrorMessage message={error} />
      <div className="form-grid">
        {fields.map((f) =>
          f.type === "select" ? (
            <Select
              key={f.key}
              label={f.label}
              required={f.required !== false}
              placeholder="Select…"
              options={f.options ?? []}
              value={values[f.key] ?? ""}
              onChange={(e) => update(f.key, e.target.value)}
            />
          ) : (
            <Input
              key={f.key}
              label={f.label}
              type={f.type ?? "text"}
              maxLength={f.maxLength}
              min={f.type === "number" ? 0 : undefined}
              step={f.type === "number" ? "0.01" : undefined}
              required={f.required !== false}
              value={values[f.key] ?? ""}
              onChange={(e) => update(f.key, e.target.value)}
            />
          ),
        )}
      </div>
      <div className="form-actions">
        <Button variant="secondary" onClick={onCancel}>
          Cancel
        </Button>
        <Button type="submit">Save record</Button>
      </div>
    </form>
  );
}
