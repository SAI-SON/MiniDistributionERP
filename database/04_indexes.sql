-- ============================================================================
-- 04_indexes.sql
-- Purpose : Create indexes on foreign keys and frequently queried columns.
-- Mode    : Modifies schema (DDL).
-- Execution: Run after 03_constraints.sql on 'distribution_erp'.
-- ============================================================================

-- Master table search & active-filter indexes
CREATE INDEX IF NOT EXISTS idx_users_is_active
    ON users (is_active);

CREATE INDEX IF NOT EXISTS idx_categories_is_active
    ON categories (is_active);

CREATE INDEX IF NOT EXISTS idx_products_category_id
    ON products (category_id);

CREATE INDEX IF NOT EXISTS idx_products_name
    ON products (name);

CREATE INDEX IF NOT EXISTS idx_products_is_active_stock
    ON products (is_active, current_stock);

CREATE INDEX IF NOT EXISTS idx_suppliers_name
    ON suppliers (name);

CREATE INDEX IF NOT EXISTS idx_suppliers_mobile
    ON suppliers (mobile);

CREATE INDEX IF NOT EXISTS idx_suppliers_is_active
    ON suppliers (is_active);

CREATE INDEX IF NOT EXISTS idx_customers_shop_name
    ON customers (shop_name);

CREATE INDEX IF NOT EXISTS idx_customers_mobile
    ON customers (mobile);

CREATE INDEX IF NOT EXISTS idx_customers_is_active_outstanding
    ON customers (is_active, outstanding_balance);

-- Transaction header & line indexes
CREATE INDEX IF NOT EXISTS idx_purchase_headers_supplier_id
    ON purchase_headers (supplier_id);

CREATE INDEX IF NOT EXISTS idx_purchase_headers_purchase_date
    ON purchase_headers (purchase_date DESC);

CREATE INDEX IF NOT EXISTS idx_purchase_headers_created_by
    ON purchase_headers (created_by);

CREATE INDEX IF NOT EXISTS idx_purchase_lines_purchase_id
    ON purchase_lines (purchase_id);

CREATE INDEX IF NOT EXISTS idx_purchase_lines_product_id
    ON purchase_lines (product_id);

CREATE INDEX IF NOT EXISTS idx_sales_headers_customer_id
    ON sales_headers (customer_id);

CREATE INDEX IF NOT EXISTS idx_sales_headers_sale_date
    ON sales_headers (sale_date DESC);

CREATE INDEX IF NOT EXISTS idx_sales_headers_payment_type_date
    ON sales_headers (payment_type, sale_date DESC);

CREATE INDEX IF NOT EXISTS idx_sales_headers_created_by
    ON sales_headers (created_by);

CREATE INDEX IF NOT EXISTS idx_sales_lines_sale_id
    ON sales_lines (sale_id);

CREATE INDEX IF NOT EXISTS idx_sales_lines_product_id
    ON sales_lines (product_id);

CREATE INDEX IF NOT EXISTS idx_collections_customer_id
    ON collections (customer_id);

CREATE INDEX IF NOT EXISTS idx_collections_collection_date
    ON collections (collection_date DESC);

CREATE INDEX IF NOT EXISTS idx_collections_payment_mode
    ON collections (payment_mode);

CREATE INDEX IF NOT EXISTS idx_collections_created_by
    ON collections (created_by);

-- Stock movement audit indexes
CREATE INDEX IF NOT EXISTS idx_stock_movements_product_date
    ON stock_movements (product_id, movement_date DESC, id DESC);

CREATE INDEX IF NOT EXISTS idx_stock_movements_movement_date
    ON stock_movements (movement_date DESC);

CREATE INDEX IF NOT EXISTS idx_stock_movements_type
    ON stock_movements (movement_type);
