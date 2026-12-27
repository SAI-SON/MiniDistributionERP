-- ============================================================================
-- 03_constraints.sql
-- Purpose : Define UNIQUE, FOREIGN KEY (ON DELETE RESTRICT), and CHECK
--           constraints across all tables.
-- Mode    : Modifies schema (DDL).
-- Execution: Run after 02_create_tables.sql on 'distribution_erp'.
-- ============================================================================

-- ----------------------------------------------------------------------------
-- UNIQUE CONSTRAINTS
-- ----------------------------------------------------------------------------
ALTER TABLE users
    ADD CONSTRAINT uq_users_username UNIQUE (username);

ALTER TABLE categories
    ADD CONSTRAINT uq_categories_name UNIQUE (name);

ALTER TABLE products
    ADD CONSTRAINT uq_products_product_code UNIQUE (product_code);

ALTER TABLE suppliers
    ADD CONSTRAINT uq_suppliers_supplier_code UNIQUE (supplier_code);

ALTER TABLE customers
    ADD CONSTRAINT uq_customers_customer_code UNIQUE (customer_code);

ALTER TABLE purchase_headers
    ADD CONSTRAINT uq_purchase_headers_purchase_number UNIQUE (purchase_number);

ALTER TABLE sales_headers
    ADD CONSTRAINT uq_sales_headers_invoice_number UNIQUE (invoice_number);

ALTER TABLE collections
    ADD CONSTRAINT uq_collections_receipt_number UNIQUE (receipt_number);

-- Prevent duplicate stock movement records for the same purchase or sales line
ALTER TABLE stock_movements
    ADD CONSTRAINT uq_stock_movements_purchase_line_id UNIQUE (purchase_line_id),
    ADD CONSTRAINT uq_stock_movements_sales_line_id UNIQUE (sales_line_id);

-- ----------------------------------------------------------------------------
-- FOREIGN KEY CONSTRAINTS (ON DELETE RESTRICT to preserve history)
-- ----------------------------------------------------------------------------
ALTER TABLE products
    ADD CONSTRAINT fk_products_category
        FOREIGN KEY (category_id) REFERENCES categories (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE purchase_headers
    ADD CONSTRAINT fk_purchase_headers_supplier
        FOREIGN KEY (supplier_id) REFERENCES suppliers (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_purchase_headers_created_by
        FOREIGN KEY (created_by) REFERENCES users (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE purchase_lines
    ADD CONSTRAINT fk_purchase_lines_purchase
        FOREIGN KEY (purchase_id) REFERENCES purchase_headers (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_purchase_lines_product
        FOREIGN KEY (product_id) REFERENCES products (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE sales_headers
    ADD CONSTRAINT fk_sales_headers_customer
        FOREIGN KEY (customer_id) REFERENCES customers (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_sales_headers_created_by
        FOREIGN KEY (created_by) REFERENCES users (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE sales_lines
    ADD CONSTRAINT fk_sales_lines_sale
        FOREIGN KEY (sale_id) REFERENCES sales_headers (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_sales_lines_product
        FOREIGN KEY (product_id) REFERENCES products (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE collections
    ADD CONSTRAINT fk_collections_customer
        FOREIGN KEY (customer_id) REFERENCES customers (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_collections_created_by
        FOREIGN KEY (created_by) REFERENCES users (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

ALTER TABLE stock_movements
    ADD CONSTRAINT fk_stock_movements_product
        FOREIGN KEY (product_id) REFERENCES products (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_stock_movements_purchase_line
        FOREIGN KEY (purchase_line_id) REFERENCES purchase_lines (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT,
    ADD CONSTRAINT fk_stock_movements_sales_line
        FOREIGN KEY (sales_line_id) REFERENCES sales_lines (id)
        ON UPDATE RESTRICT ON DELETE RESTRICT;

-- ----------------------------------------------------------------------------
-- CHECK CONSTRAINTS
-- ----------------------------------------------------------------------------
ALTER TABLE products
    ADD CONSTRAINT ck_products_purchase_rate_non_negative CHECK (purchase_rate >= 0),
    ADD CONSTRAINT ck_products_selling_rate_non_negative  CHECK (selling_rate >= 0),
    ADD CONSTRAINT ck_products_current_stock_non_negative CHECK (current_stock >= 0);

ALTER TABLE customers
    ADD CONSTRAINT ck_customers_outstanding_non_negative CHECK (outstanding_balance >= 0);

ALTER TABLE purchase_headers
    ADD CONSTRAINT ck_purchase_headers_total_positive CHECK (total_amount > 0);

ALTER TABLE purchase_lines
    ADD CONSTRAINT ck_purchase_lines_quantity_positive     CHECK (quantity > 0),
    ADD CONSTRAINT ck_purchase_lines_rate_non_negative     CHECK (purchase_rate >= 0),
    ADD CONSTRAINT ck_purchase_lines_amount_matches        CHECK (line_amount = ROUND(quantity * purchase_rate, 2));

ALTER TABLE sales_headers
    ADD CONSTRAINT ck_sales_headers_payment_type_valid CHECK (payment_type IN ('Cash', 'Credit')),
    ADD CONSTRAINT ck_sales_headers_total_positive     CHECK (total_amount > 0);

ALTER TABLE sales_lines
    ADD CONSTRAINT ck_sales_lines_quantity_positive  CHECK (quantity > 0),
    ADD CONSTRAINT ck_sales_lines_rate_non_negative  CHECK (selling_rate >= 0),
    ADD CONSTRAINT ck_sales_lines_amount_matches     CHECK (line_amount = ROUND(quantity * selling_rate, 2));

ALTER TABLE collections
    ADD CONSTRAINT ck_collections_amount_positive   CHECK (collection_amount > 0),
    ADD CONSTRAINT ck_collections_payment_mode_valid CHECK (payment_mode IN ('Cash', 'UPI', 'Bank Transfer'));

ALTER TABLE stock_movements
    ADD CONSTRAINT ck_stock_movements_type_valid         CHECK (movement_type IN ('IN', 'OUT')),
    ADD CONSTRAINT ck_stock_movements_quantity_positive  CHECK (quantity > 0),
    ADD CONSTRAINT ck_stock_movements_before_non_negative CHECK (stock_before >= 0),
    ADD CONSTRAINT ck_stock_movements_after_non_negative CHECK (stock_after >= 0),
    ADD CONSTRAINT ck_stock_movements_line_reference_exclusivity CHECK (
        (movement_type = 'IN'  AND purchase_line_id IS NOT NULL AND sales_line_id IS NULL)
        OR
        (movement_type = 'OUT' AND sales_line_id IS NOT NULL AND purchase_line_id IS NULL)
    ),
    ADD CONSTRAINT ck_stock_movements_balance_math CHECK (
        (movement_type = 'IN'  AND stock_after = stock_before + quantity)
        OR
        (movement_type = 'OUT' AND stock_after = stock_before - quantity)
    );
