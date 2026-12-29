import {
  AreaChart,
  Area,
  BarChart,
  Bar,
  Line,
  ComposedChart,
  Cell,
  XAxis,
  YAxis,
  Tooltip,
  CartesianGrid,
  ResponsiveContainer,
  PieChart,
  Pie,
  Legend,
} from "recharts";

import type { DashboardAnalyticsView } from "../dashboard.data";
import { formatCurrency } from "../../../utils/formatCurrency";

const CATEGORY_COLORS = [
  "#6366F1",
  "#0F766E",
  "#3B82F6",
  "#F59E0B",
  "#EC4899",
  "#8B5CF6",
];

const tooltipStyle = {
  borderRadius: "10px",
  border: "1px solid #E2E8F0",
  boxShadow: "0 8px 24px rgba(15, 23, 42, 0.08)",
  fontSize: "13px",
};

function formatCompact(value: unknown): string {
  return Number(value).toLocaleString("en-IN", {
    notation: "compact",
  });
}

function prepareTrend(rows: DashboardAnalyticsView["dailyAnalytics"]) {
  if (rows.length <= 31) {
    return rows.map((row) => ({
      ...row,
      label: row.date.split("-").reverse().slice(0, 2).join("/"),
    }));
  }

  const months = new Map<
    string,
    { date: string; label: string; sales: number; purchases: number; collections: number }
  >();

  for (const row of rows) {
    const month = row.date.slice(0, 7);
    const entry = months.get(month) ?? {
      date: month,
      label: month,
      sales: 0,
      purchases: 0,
      collections: 0,
    };
    entry.sales += row.sales;
    entry.purchases += row.purchases;
    entry.collections += row.collections;
    months.set(month, entry);
  }

  return Array.from(months.values());
}

function HorizontalRankingChart({
  title,
  subtitle,
  emptyText,
  data,
  dataKey,
  nameKey,
  seriesLabel,
  color,
  colors,
}: {
  title: string;
  subtitle: string;
  emptyText: string;
  data: Record<string, unknown>[];
  dataKey: string;
  nameKey: string;
  seriesLabel: string;
  color: string;
  colors?: string[];
}) {
  return (
    <section className="panel analytics-panel">
      <div className="section-heading">
        <div>
          <h2>{title}</h2>
          <p>{subtitle}</p>
        </div>
      </div>

      {data.length > 0 ? (
        <ResponsiveContainer width="100%" height={260}>
          <BarChart
            data={data}
            layout="vertical"
            margin={{ left: 8, right: 16 }}
          >
            <CartesianGrid
              horizontal={false}
              strokeDasharray="4 4"
              stroke="#E2E8F0"
            />
            <XAxis
              type="number"
              tick={{ fontSize: 11, fill: "#64748B" }}
              tickLine={false}
              axisLine={{ stroke: "#E2E8F0" }}
              tickFormatter={formatCompact}
            />
            <YAxis
              type="category"
              dataKey={nameKey}
              width={118}
              tick={{ fontSize: 11, fill: "#334155" }}
              tickLine={false}
              axisLine={false}
            />
            <Tooltip
              contentStyle={tooltipStyle}
              formatter={(value) => formatCurrency(Number(value))}
            />
            <Bar
              dataKey={dataKey}
              name={seriesLabel}
              fill={color}
              maxBarSize={22}
              radius={[0, 6, 6, 0]}
            >
              {colors &&
                data.map((_, idx) => (
                  <Cell key={idx} fill={colors[idx % colors.length]} />
                ))}
            </Bar>
          </BarChart>
        </ResponsiveContainer>
      ) : (
        <div className="analytics-empty">{emptyText}</div>
      )}
    </section>
  );
}

export default function DashboardCharts({
  data,
}: {
  data: DashboardAnalyticsView;
}) {
  const trend = prepareTrend(data.dailyAnalytics);
  const hasTrendActivity = trend.some(
    (row) => row.sales > 0 || row.purchases > 0 || row.collections > 0,
  );

  const {
    totalSales,
    totalPurchases,
    totalCollections,
    cashSales,
    creditSales,
    activeProducts,
    outOfStock,
  } = data.metrics;

  const netCashFlow = totalCollections - totalPurchases;
  const grossMarginSpread = totalSales - totalPurchases;
  const collectionRate =
    totalSales > 0 ? Math.round((totalCollections / totalSales) * 100) : 0;
  const inStockRate =
    activeProducts > 0
      ? Math.round(((activeProducts - outOfStock) / activeProducts) * 100)
      : 0;

  const paymentData = [
    { name: "Cash Sales", amount: cashSales, color: "#0F766E" },
    { name: "Credit Sales", amount: creditSales, color: "#F59E0B" },
  ];

  const paymentTotal = cashSales + creditSales;

  return (
    <div className="analytics-stack">
      {/* Analytical Ratios Strip */}

      <div className="analytics-insights-strip">
        <div className="analytics-insight-item">
          <span>Sales - Purchases</span>
          <strong
            className={
              grossMarginSpread >= 0
                ? "analytics-positive-text"
                : "analytics-danger-text"
            }
          >
            {grossMarginSpread >= 0 ? "+" : ""}
            {formatCurrency(grossMarginSpread)}
          </strong>
          <small>Trading spread in period</small>
        </div>

        <div className="analytics-insight-item">
          <span>Net Cash Flow</span>
          <strong
            className={
              netCashFlow >= 0
                ? "analytics-positive-text"
                : "analytics-danger-text"
            }
          >
            {netCashFlow >= 0 ? "+" : ""}
            {formatCurrency(netCashFlow)}
          </strong>
          <small>Collections minus purchases</small>
        </div>

        <div className="analytics-insight-item">
          <span>Collection Ratio</span>
          <strong>{collectionRate}%</strong>
          <small>Collections vs total sales</small>
        </div>

        <div className="analytics-insight-item">
          <span>Stock Availability</span>
          <strong>{inStockRate}%</strong>
          <small>
            {Math.max(activeProducts - outOfStock, 0)} of {activeProducts}{" "}
            active in stock
          </small>
        </div>
      </div>

      {/* Row 1: Combined Trend + Payment Mix */}

      <div className="analytics-chart-grid">
        <section className="panel analytics-panel">
          <div className="section-heading">
            <div>
              <h2>Sales, Purchases &amp; Collections</h2>
              <p>Combined transaction volume and collection trend</p>
            </div>
          </div>

          {hasTrendActivity ? (
            <div className="analytics-chart">
              <ResponsiveContainer width="100%" height={290}>
                <ComposedChart data={trend}>
                  <CartesianGrid
                    strokeDasharray="4 4"
                    vertical={false}
                    stroke="#E2E8F0"
                  />
                  <XAxis
                    dataKey="label"
                    tick={{ fontSize: 11, fill: "#64748B" }}
                    tickLine={false}
                    axisLine={{ stroke: "#E2E8F0" }}
                  />
                  <YAxis
                    tick={{ fontSize: 11, fill: "#64748B" }}
                    tickLine={false}
                    axisLine={false}
                    width={65}
                    tickFormatter={formatCompact}
                  />
                  <Tooltip
                    contentStyle={tooltipStyle}
                    formatter={(value) => formatCurrency(Number(value))}
                  />
                  <Legend />
                  <Bar
                    dataKey="sales"
                    name="Sales"
                    fill="#0F766E"
                    maxBarSize={24}
                    radius={[4, 4, 0, 0]}
                  />
                  <Bar
                    dataKey="purchases"
                    name="Purchases"
                    fill="#3B82F6"
                    maxBarSize={24}
                    radius={[4, 4, 0, 0]}
                  />
                  <Line
                    type="monotone"
                    dataKey="collections"
                    name="Collections"
                    stroke="#16A34A"
                    strokeWidth={2.5}
                    dot={{ r: 3, fill: "#16A34A" }}
                    activeDot={{ r: 5 }}
                  />
                </ComposedChart>
              </ResponsiveContainer>
            </div>
          ) : (
            <div className="analytics-empty">
              No sales, purchases, or collections in this period
            </div>
          )}
        </section>

        <section className="panel analytics-panel">
          <div className="section-heading">
            <div>
              <h2>Payment Breakdown</h2>
              <p>Cash sales vs credit sales</p>
            </div>
          </div>

          {paymentTotal > 0 ? (
            <>
              <div className="analytics-donut-wrap">
                <ResponsiveContainer width="100%" height={220}>
                  <PieChart>
                    <Pie
                      data={paymentData}
                      dataKey="amount"
                      nameKey="name"
                      innerRadius="60%"
                      outerRadius="84%"
                      paddingAngle={3}
                    >
                      {paymentData.map((item) => (
                        <Cell key={item.name} fill={item.color} />
                      ))}
                    </Pie>
                    <Tooltip
                      contentStyle={tooltipStyle}
                      formatter={(value) => formatCurrency(Number(value))}
                    />
                  </PieChart>
                </ResponsiveContainer>

                <div className="analytics-donut-center">
                  <small>Total</small>
                  <strong>{formatCompact(paymentTotal)}</strong>
                </div>
              </div>

              {paymentData.map((item) => {
                const share = Math.round((item.amount / paymentTotal) * 100);
                return (
                  <div className="analytics-payment-row" key={item.name}>
                    <span>
                      <i style={{ background: item.color }} />
                      {item.name} ({share}%)
                    </span>
                    <strong>{formatCurrency(item.amount)}</strong>
                  </div>
                );
              })}
            </>
          ) : (
            <div className="analytics-empty">No sales in this period</div>
          )}
        </section>
      </div>

      {/* Row 2: Collection Trend + Top Categories */}

      <div className="analytics-two-columns">
        <section className="panel analytics-panel">
          <div className="section-heading">
            <div>
              <h2>Collection Trend</h2>
              <p>Customer payments received over time</p>
            </div>
          </div>

          {hasTrendActivity ? (
            <ResponsiveContainer width="100%" height={260}>
              <AreaChart data={trend}>
                <defs>
                  <linearGradient
                    id="collectionsGradient"
                    x1="0"
                    y1="0"
                    x2="0"
                    y2="1"
                  >
                    <stop offset="5%" stopColor="#22C55E" stopOpacity={0.32} />
                    <stop offset="95%" stopColor="#22C55E" stopOpacity={0.02} />
                  </linearGradient>
                </defs>
                <CartesianGrid
                  vertical={false}
                  strokeDasharray="4 4"
                  stroke="#E2E8F0"
                />
                <XAxis
                  dataKey="label"
                  tick={{ fontSize: 11, fill: "#64748B" }}
                  tickLine={false}
                  axisLine={{ stroke: "#E2E8F0" }}
                />
                <YAxis
                  width={65}
                  tick={{ fontSize: 11, fill: "#64748B" }}
                  tickLine={false}
                  axisLine={false}
                  tickFormatter={formatCompact}
                />
                <Tooltip
                  contentStyle={tooltipStyle}
                  formatter={(value) => formatCurrency(Number(value))}
                />
                <Area
                  type="monotone"
                  dataKey="collections"
                  name="Collections"
                  stroke="#16A34A"
                  strokeWidth={2.5}
                  fill="url(#collectionsGradient)"
                  activeDot={{ r: 5 }}
                />
              </AreaChart>
            </ResponsiveContainer>
          ) : (
            <div className="analytics-empty">No collections in this period</div>
          )}
        </section>

        <HorizontalRankingChart
          title="Top Categories"
          subtitle="Categories ranked by sales value"
          emptyText="No category sales available"
          data={data.categorySales}
          dataKey="amount"
          nameKey="name"
          seriesLabel="Sales"
          color="#6366F1"
          colors={CATEGORY_COLORS}
        />
      </div>

      {/* Row 3: Top Products + Top Outstanding Customers */}

      <div className="analytics-two-columns">
        <HorizontalRankingChart
          title="Top Selling Products"
          subtitle="Revenue contribution by product"
          emptyText="No product sales in this period"
          data={data.topProducts}
          dataKey="amount"
          nameKey="name"
          seriesLabel="Revenue"
          color="#0F766E"
        />

        <HorizontalRankingChart
          title="Top Outstanding Customers"
          subtitle="Highest pending customer balances"
          emptyText="No pending customer balances"
          data={data.outstandingCustomers}
          dataKey="outstanding"
          nameKey="name"
          seriesLabel="Outstanding"
          color="#EF4444"
        />
      </div>

      {data.topSuppliers.length > 0 && (
        <HorizontalRankingChart
          title="Top Suppliers by Purchase Value"
          subtitle="Procurement spend across key suppliers"
          emptyText="No supplier purchases in this period"
          data={data.topSuppliers}
          dataKey="amount"
          nameKey="name"
          seriesLabel="Purchases"
          color="#3B82F6"
        />
      )}
    </div>
  );
}
