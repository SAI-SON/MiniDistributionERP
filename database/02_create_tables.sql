-- ============================================================================
-- 02_create_tables.sql
-- Purpose : Create all 11 relational tables for Mini Distribution ERP.
-- Safety  : Uses CREATE TABLE IF NOT EXISTS; does not drop existing tables.
-- Mode    : Modifies schema (DDL).
-- Execution: Run connected to the 'distribution_erp' database.
-- ============================================================================

-- 1. users: Administrator accounts
CREATE TABLE IF NOT EXISTS users (
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    username      VARCHAR(50)  NOT NULL,
    password_hash VARCHAR(255) NOT NULL,
    full_name     VARCHAR(100) NOT NULL,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- 2. categories: Product categories
CREATE TABLE IF NOT EXISTS categories (
    id         INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    name       VARCHAR(100) NOT NULL,
    is_active  BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- 3. products: Product catalog and real-time warehouse stock
CREATE TABLE IF NOT EXISTS products (
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    product_code  VARCHAR(30)    NOT NULL,
    name          VARCHAR(150)   NOT NULL,
    category_id   INTEGER        NOT NULL,
    unit          VARCHAR(20)    NOT NULL,
    purchase_rate NUMERIC(18, 2) NOT NULL,
    selling_rate  NUMERIC(18, 2) NOT NULL,
    current_stock INTEGER        NOT NULL DEFAULT 0,
    is_active     BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- 4. suppliers: Wholesale product suppliers
CREATE TABLE IF NOT EXISTS suppliers (
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    supplier_code VARCHAR(30)  NOT NULL,
    name          VARCHAR(150) NOT NULL,
    mobile        VARCHAR(20)  NOT NULL,
    address       VARCHAR(300) NOT NULL,
    is_active     BOOLEAN      NOT NULL DEFAULT TRUE,
    created_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    updated_at    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
);

-- 5. customers: Retail shop customers and outstanding balances
CREATE TABLE IF NOT EXISTS customers (
    id                  INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_code       VARCHAR(30)    NOT NULL,
    shop_name           VARCHAR(150)   NOT NULL,
    contact_person      VARCHAR(100)   NOT NULL,
    mobile              VARCHAR(20)    NOT NULL,
    address             VARCHAR(300)   NOT NULL,
    outstanding_balance NUMERIC(18, 2) NOT NULL DEFAULT 0.00,
    is_active           BOOLEAN        NOT NULL DEFAULT TRUE,
    created_at          TIMESTAMPTZ    NOT NULL DEFAULT NOW(),
    updated_at          TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- 6. purchase_headers: Main purchase invoice records
CREATE TABLE IF NOT EXISTS purchase_headers (
    id                         INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    purchase_number            VARCHAR(40)    NOT NULL,
    purchase_date              DATE           NOT NULL,
    supplier_id                INTEGER        NOT NULL,
    supplier_invoice_reference VARCHAR(60)    NULL,
    total_amount               NUMERIC(18, 2) NOT NULL,
    created_by                 INTEGER        NOT NULL,
    created_at                 TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- 7. purchase_lines: Individual product lines per purchase invoice
CREATE TABLE IF NOT EXISTS purchase_lines (
    id            INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    purchase_id   INTEGER        NOT NULL,
    product_id    INTEGER        NOT NULL,
    quantity      INTEGER        NOT NULL,
    purchase_rate NUMERIC(18, 2) NOT NULL,
    line_amount   NUMERIC(18, 2) NOT NULL
);

-- 8. sales_headers: Main sales invoice records (Cash / Credit)
CREATE TABLE IF NOT EXISTS sales_headers (
    id             INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    invoice_number VARCHAR(40)    NOT NULL,
    sale_date      DATE           NOT NULL,
    customer_id    INTEGER        NOT NULL,
    payment_type   VARCHAR(20)    NOT NULL,
    total_amount   NUMERIC(18, 2) NOT NULL,
    created_by     INTEGER        NOT NULL,
    created_at     TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- 9. sales_lines: Individual product lines per sales invoice
CREATE TABLE IF NOT EXISTS sales_lines (
    id           INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    sale_id      INTEGER        NOT NULL,
    product_id   INTEGER        NOT NULL,
    quantity     INTEGER        NOT NULL,
    selling_rate NUMERIC(18, 2) NOT NULL,
    line_amount  NUMERIC(18, 2) NOT NULL
);

-- 10. collections: Customer payment receipts against outstanding balances
CREATE TABLE IF NOT EXISTS collections (
    id                INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    receipt_number    VARCHAR(40)    NOT NULL,
    collection_date   DATE           NOT NULL,
    customer_id       INTEGER        NOT NULL,
    collection_amount NUMERIC(18, 2) NOT NULL,
    payment_mode      VARCHAR(20)    NOT NULL,
    remarks           VARCHAR(255)   NULL,
    created_by        INTEGER        NOT NULL,
    created_at        TIMESTAMPTZ    NOT NULL DEFAULT NOW()
);

-- 11. stock_movements: Immutable stock IN/OUT audit ledger
CREATE TABLE IF NOT EXISTS stock_movements (
    id               INTEGER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    product_id       INTEGER     NOT NULL,
    movement_type    VARCHAR(10) NOT NULL,
    purchase_line_id INTEGER     NULL,
    sales_line_id    INTEGER     NULL,
    quantity         INTEGER     NOT NULL,
    stock_before     INTEGER     NOT NULL,
    stock_after      INTEGER     NOT NULL,
    movement_date    DATE        NOT NULL,
    created_at       TIMESTAMPTZ NOT NULL DEFAULT NOW()
);
