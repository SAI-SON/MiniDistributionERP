# Database Schema Specification — `distribution_erp`

## 1. Design Standards

- **Database Engine**: PostgreSQL
- **Naming Convention**: `snake_case`
- **Primary Keys**: `INTEGER GENERATED ALWAYS AS IDENTITY`
- **Financial Precision**: `NUMERIC(18, 2)` (never `FLOAT` or `DOUBLE`)
- **Quantities**: `INTEGER`
- **Dates & Timestamps**: `DATE` for business dates; `TIMESTAMPTZ` for audit timestamps (`DEFAULT NOW()`)
- **Deletion Policy**: `ON DELETE RESTRICT` on all foreign keys; master tables use `is_active` (`BOOLEAN DEFAULT TRUE`) for soft deactivation.

## 2. Tables Overview

| # | Table | Purpose |
| :--- | :--- | :--- |
| 1 | `users` | Administrator accounts and audit attribution |
| 2 | `categories` | Product classification |
| 3 | `products` | Product catalog, rates, and real-time `current_stock` |
| 4 | `suppliers` | Wholesale suppliers |
| 5 | `customers` | Retail shops and `outstanding_balance` |
| 6 | `purchase_headers` | Purchase invoice headers |
| 7 | `purchase_lines` | Product line items per purchase invoice |
| 8 | `sales_headers` | Cash and Credit sales invoice headers |
| 9 | `sales_lines` | Product line items per sales invoice |
| 10 | `collections` | Customer payments against outstanding balances |
| 11 | `stock_movements` | Immutable stock IN/OUT ledger (`1:1` with purchase/sales lines) |

## 3. Constraint-Enforced vs. Transactional Rules

### Enforced by PostgreSQL Constraints (`03_constraints.sql`)
- **Unique business identifiers**: `users.username`, `categories.name`, `products.product_code`, `suppliers.supplier_code`, `customers.customer_code`, `purchase_headers.purchase_number`, `sales_headers.invoice_number`, `collections.receipt_number`.
- **1:1 movement uniqueness**: `UNIQUE (purchase_line_id)` and `UNIQUE (sales_line_id)` on `stock_movements`.
- **Non-negative stock & balances**: `products.current_stock >= 0`, `customers.outstanding_balance >= 0`.
- **Positive quantities & amounts**: `quantity > 0`, `total_amount > 0`, `collection_amount > 0`, `line_amount = ROUND(quantity * rate, 2)`.
- **Valid enums**: `payment_type IN ('Cash', 'Credit')`, `payment_mode IN ('Cash', 'UPI', 'Bank Transfer')`, `movement_type IN ('IN', 'OUT')`.
- **Movement integrity**: Exactly one of `purchase_line_id` (`IN`) or `sales_line_id` (`OUT`) must be non-null, and `stock_after` must equal `stock_before ± quantity`.

### Enforced by Transactional Logic (`06_transaction_examples.sql`)
- **Atomic multi-table writes**: `BEGIN ... COMMIT` ensures header, lines, stock/balance updates, and `stock_movements` succeed or fail together.
- **Concurrency control**: `SELECT ... FOR UPDATE` locks target `products` (ordered by `id` to prevent deadlocks) and `customers` rows.
- **Stock & credit validation**: Verifies `current_stock >= requested_qty` before sales and `outstanding_balance >= collection_amount` before collections.
- **Immutability**: Completed transaction tables should only be granted `SELECT` and `INSERT` privileges to application roles (no `UPDATE`/`DELETE`).
