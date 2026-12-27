import { formatCurrency } from "../../../utils/formatCurrency";
export default function WeeklySalesChart({
  days,
}: {
  days: { label: string; date: string; amount: number }[];
}) {
  const max = Math.max(1, ...days.map((d) => d.amount));
  return (
    <section className="panel chart-panel">
      <div className="section-heading">
        <div>
          <h2>Weekly sales</h2>
          <p>Last seven days · INR</p>
        </div>
      </div>
      <div className="chart-area">
        <div className="chart-axis">
          {[1, 0.75, 0.5, 0.25, 0].map((f) => (
            <span key={f}>{formatCurrency(max * f)}</span>
          ))}
        </div>
        <div className="chart-bars">
          {days.map((d) => (
            <div className="chart-column" key={d.date}>
              <div
                className="bar-track"
                title={d.date + ": " + formatCurrency(d.amount)}
              >
                <div
                  className="chart-bar"
                  style={{ height: (d.amount / max) * 100 + "%" }}
                />
              </div>
              <span>{d.label}</span>
            </div>
          ))}
        </div>
      </div>
      <p className="helper-text">
        {days.every((d) => d.amount === 0)
          ? "No sales recorded in this period."
          : "Hover over a bar for its exact amount."}
      </p>
    </section>
  );
}
