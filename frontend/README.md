# Mini Distribution ERP – frontend

A complete local React / TypeScript / Vite UI prototype for the internship assignment. The existing `src/components`, `features`, `layouts`, `context`, `hooks`, `lib`, `routes`, `types`, `utils` and `constants` structure is preserved.

## Run as a separate project (recommended first)

Extract the ZIP and open a terminal in `frontend`.

```bash
npm ci
npm run dev
```

Open the URL printed by Vite (usually http://localhost:5173). Choose **Enter demo workspace**. No password is needed because the login is only a demonstration. For an actual secure login, backend access controls and password hashing are required.

## Copy into your existing frontend

1. Stop the Vite server and commit or back up your existing work.
2. Copy the source files from the extracted `frontend/src` into the matching existing paths, reviewing file conflicts. The source is intended to replace the earlier pending-page demo. Keep your unrelated assets.
3. Install runtime dependencies in your existing frontend:
   ```bash
   npm install lucide-react react-router-dom
   npm install -D tailwindcss @tailwindcss/vite
   ```
   Keep your existing compatible React, TypeScript and Vite versions. The included package and lockfile belong to the independently tested standalone copy; do not blindly overwrite your existing project configuration.
4. Ensure `vite.config.ts` has the React and Tailwind plugins, and your TypeScript configuration uses bundler resolution, `noEmit` and `allowImportingTsExtensions: true`. Copy the included config only if appropriate.
5. Optionally copy `public/favicon.svg` and the favicon/title changes from `index.html`.
6. Run `npm run build` and `npm run dev`.

## Modules

- Dashboard: summaries, seven-day sales chart, quick actions, recent transactions.
- Categories, Products, Suppliers, Customers: create, edit, search, filter, activate/deactivate. No hard delete.
- Purchases and Sales: dynamic multiple-line forms, history, read-only details, server-like mock validation.
- Inventory: current stock and stock IN/OUT movement history.
- Collections: record payments, receipt history, previous and remaining outstanding.
- Reports: purchase, sales, stock, outstanding and collection reports.
- Demo session and protected navigation (not real authentication).

## Test the exact business scenario

The seed contains Product A – Soap (PRD-001), ABC Wholesale, and Sri Murugan Stores, plus two other sample products. All stock and balances start at zero.

1. Purchase 100 units of Product A at ₹80 (enter a supplier invoice reference).
2. Post cash sale of 20 units at ₹100.
3. Post credit sale of 30 units at ₹100.
4. Record collection of ₹1,000.
5. Attempt sale of 60 units; it must be rejected.
6. Attempt collection of ₹3,000; it must be rejected.
7. Reload and visit dashboard and reports.

Expected: purchases ₹8,000; sales ₹5,000; outstanding ₹2,000; collections ₹1,000; closing stock 50 units.
Dashboard counts three active seeded products, not one. Use the specific Product A for acceptance.

To reset the synthetic demo only, use browser DevTools > Application > Local Storage and remove the `distribution-erp-demo-v1` key, then reload. This deletes only data stored by this mock frontend.

## Verification

```bash
npm test
npm run build
```

Node.js 22.18+ is recommended for the test runner with native TypeScript stripping (verified with Node 24).
Five automated business-rule tests pass. Browser smoke-tested purchase, cash and credit sales, collection, failed oversell and overcollection, dashboard totals, stock and outstanding report, category creation and mobile navigation. Desktop dashboard visually inspected.

## Limitations

No ASP.NET Core, PostgreSQL, HTTP API, JWT or real authentication is included. Store state persists in browser localStorage, not a database. The mock logic is synchronous in a single tab; it is not safe as a production transaction service or against concurrent users/tabs. Financial math uses JS numbers rounded to two decimals and must be replaced with authoritative server-side decimal calculations. Historical transactions are read-only through this UI but browser storage is editable. No production roles, invoice export or PDF/Excel export included. Receipts and invoices are local demo numbers; backend should provide unique numbered transactions, idempotency and atomic database transactions.

Use the existing backend and PostgreSQL later: replace the mock data access and demo auth with verified API endpoints.
