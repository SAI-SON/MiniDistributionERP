# Mini Distribution ERP — PostgreSQL Database Scripts

Relational PostgreSQL database design and SQL scripts for an FMCG wholesale distribution system (`distribution_erp`).

## Script Execution Order

Run the scripts in exact numerical order. Do **not** drop or overwrite an existing database automatically.

| Order | File | Purpose | Modifies Data / Schema? |
| :--- | :--- | :--- | :--- |
| 1 | `01_create_database.sql` | Creates `distribution_erp` if it does not exist (run on `postgres` DB) | Modifies server catalog |
| 2 | `02_create_tables.sql` | Creates all 11 tables with identity PKs, types, and defaults | Modifies schema (DDL) |
| 3 | `03_constraints.sql` | Adds `UNIQUE`, `FOREIGN KEY (RESTRICT)`, and `CHECK` constraints | Modifies schema (DDL) |
| 4 | `04_indexes.sql` | Creates indexes on FKs and frequently queried columns | Modifies schema (DDL) |
| 5 | `05_seed_data.sql` | Inserts 1 admin, 5 categories, 20 products, 5 suppliers, 10 customers | **Modifies data (INSERT)** |
| 6 | `06_transaction_examples.sql` | Demonstrates Purchase, Cash Sale, Credit Sale, and Collection transactions | **Modifies data (DML)** |
| 7 | `07_report_queries.sql` | 22 operational/report queries + stock & outstanding reconciliation | **Read-only (SELECT)** |
| 8 | `08_test_queries.sql` | Runs the 7-step end-to-end scenario and verifies rejections/totals | **Modifies test data** |

## Documentation Files

- `ERDiagram.md` — Mermaid ER diagram and relationship table.
- `DatabaseSchema.md` — Table specifications, constraints, and transactional rules.

## Running with `psql`

```powershell
# 1. Create database (connected to default 'postgres' database)
psql -U postgres -d postgres -f database/01_create_database.sql

# 2-5. Create schema, constraints, indexes, and seed master data
psql -U postgres -d distribution_erp -f database/02_create_tables.sql
psql -U postgres -d distribution_erp -f database/03_constraints.sql
psql -U postgres -d distribution_erp -f database/04_indexes.sql
psql -U postgres -d distribution_erp -f database/05_seed_data.sql

# 6-8. Optional examples, reports, and test scenario
psql -U postgres -d distribution_erp -f database/06_transaction_examples.sql
psql -U postgres -d distribution_erp -f database/07_report_queries.sql
psql -U postgres -d distribution_erp -f database/08_test_queries.sql
```

## Running with pgAdmin

1. Open **Query Tool** on the `postgres` database and run `CREATE DATABASE distribution_erp;` (only if it does not already exist).
2. Connect **Query Tool** to `distribution_erp` and execute `02_create_tables.sql` through `05_seed_data.sql` in order.
3. Run `06_transaction_examples.sql`, `07_report_queries.sql`, or `08_test_queries.sql` as needed.
