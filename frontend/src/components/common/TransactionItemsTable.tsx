import { Plus, Trash2 } from "lucide-react";
import { useERP } from "../../hooks/useERP";
import type { Line } from "../../features/purchases/purchase.types";
import { formatCurrency } from "../../utils/formatCurrency";
import { lineTotal } from "../../lib/store";
import Button from "../ui/Button";
export default function TransactionItemsTable({
  kind,
  lines,
  onChange,
}: {
  kind: "purchase" | "sale";
  lines: Line[];
  onChange: (lines: Line[]) => void;
}) {
  const { store } = useERP();
  const available = store.products.filter(
    (p) =>
      p.active &&
      store.categories.some((c) => c.id === p.categoryId && c.active),
  );
  function change(index: number, patch: Partial<Line>) {
    onChange(
      lines.map((line, i) => (i === index ? { ...line, ...patch } : line)),
    );
  }
  return (
    <div>
      <div className="section-heading">
        <h2>Products</h2>
        <Button
          variant="secondary"
          onClick={() =>
            onChange([...lines, { productId: "", quantity: 1, rate: 0 }])
          }
        >
          <Plus size={17} /> Add product
        </Button>
      </div>
      <div className="table-wrap">
        <table className="data-table line-table">
          <thead>
            <tr>
              <th>Product</th>
              {kind === "sale" && <th>Stock</th>}
              <th>Quantity</th>
              <th>Rate (₹)</th>
              <th>Amount</th>
              <th>
                <span className="sr-only">Remove</span>
              </th>
            </tr>
          </thead>
          <tbody>
            {lines.map((line, index) => (
              <tr key={index}>
                <td>
                  <select
                    aria-label={"Product " + (index + 1)}
                    required
                    value={line.productId}
                    onChange={(e) => {
                      const p = available.find((p) => p.id === e.target.value);
                      change(index, {
                        productId: e.target.value,
                        rate: p
                          ? kind === "purchase"
                            ? p.purchaseRate
                            : p.sellingRate
                          : 0,
                      });
                    }}
                  >
                    <option value="">Select product</option>
                    {available.map((p) => (
                      <option key={p.id} value={p.id}>
                        {p.code} · {p.name}
                      </option>
                    ))}
                  </select>
                </td>
                {kind === "sale" && (
                  <td>
                    {store.products.find((p) => p.id === line.productId)
                      ?.stock ?? "—"}
                  </td>
                )}
                <td>
                  <input
                    aria-label={"Quantity " + (index + 1)}
                    type="number"
                    min={1}
                    step={1}
                    required
                    value={Number.isNaN(line.quantity) ? "" : line.quantity}
                    onChange={(e) =>
                      change(index, { quantity: e.target.valueAsNumber })
                    }
                  />
                </td>
                <td>
                  <input
                    aria-label={"Rate " + (index + 1)}
                    type="number"
                    min={0}
                    step="0.01"
                    required
                    value={Number.isNaN(line.rate) ? "" : line.rate}
                    onChange={(e) =>
                      change(index, { rate: e.target.valueAsNumber })
                    }
                  />
                </td>
                <td className="money">
                  {formatCurrency(
                    Number.isFinite(lineTotal(line)) ? lineTotal(line) : 0,
                  )}
                </td>
                <td>
                  <button
                    type="button"
                    className="icon-button danger"
                    aria-label={"Remove row " + (index + 1)}
                    disabled={lines.length <= 1}
                    onClick={() =>
                      onChange(lines.filter((_, i) => i !== index))
                    }
                  >
                    <Trash2 size={18} />
                  </button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}
