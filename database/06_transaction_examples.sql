-- ============================================================================
-- 06_transaction_examples.sql
-- Purpose : Demonstrate atomic, concurrency-safe PostgreSQL transactions for:
--           1. Purchase (Stock IN)
--           2. Cash Sale (Stock OUT, no outstanding change)
--           3. Credit Sale (Stock OUT, increases customer outstanding)
--           4. Payment Collection (reduces customer outstanding, no stock change)
-- Mode    : Modifies data (transactional DML examples).
-- Execution: Run after 05_seed_data.sql on 'distribution_erp'.
-- ============================================================================

-- ============================================================================
-- EXAMPLE 1: PURCHASE TRANSACTION
-- Business Rule:
--   - Insert purchase_headers & purchase_lines
--   - Lock product rows FOR UPDATE (ordered by id to avoid deadlocks)
--   - Increase products.current_stock
--   - Insert stock_movements (movement_type = 'IN')
-- ============================================================================
BEGIN;

WITH new_purchase AS (
    INSERT INTO purchase_headers (
        purchase_number, purchase_date, supplier_id, supplier_invoice_reference, total_amount, created_by
    )
    VALUES (
        'PUR-2026-0001',
        CURRENT_DATE,
        (SELECT id FROM suppliers WHERE supplier_code = 'SUP-001'),
        'INV-SUP-9012',
        4200.00 + 2400.00, -- 100 * 42.00 + 50 * 48.00
        (SELECT id FROM users WHERE username = 'admin')
    )
    RETURNING id, purchase_date
),
line_inputs AS (
    SELECT
        p.id AS product_id,
        v.qty,
        v.rate,
        ROUND(v.qty * v.rate, 2) AS line_amount
    FROM (VALUES
        ('PRD-001', 100, 42.00),
        ('PRD-002',  50, 48.00)
    ) AS v(product_code, qty, rate)
    JOIN products p ON p.product_code = v.product_code
    ORDER BY p.id
),
locked_products AS (
    SELECT p.id, p.current_stock
    FROM products p
    JOIN line_inputs li ON li.product_id = p.id
    ORDER BY p.id
    FOR UPDATE
),
inserted_lines AS (
    INSERT INTO purchase_lines (purchase_id, product_id, quantity, purchase_rate, line_amount)
    SELECT np.id, li.product_id, li.qty, li.rate, li.line_amount
    FROM new_purchase np
    CROSS JOIN line_inputs li
    RETURNING id AS purchase_line_id, product_id, quantity
),
updated_stock AS (
    UPDATE products p
    SET
        current_stock = lp.current_stock + il.quantity,
        updated_at    = NOW()
    FROM locked_products lp
    JOIN inserted_lines il ON il.product_id = lp.id
    WHERE p.id = lp.id
    RETURNING p.id AS product_id, lp.current_stock AS stock_before, p.current_stock AS stock_after
)
INSERT INTO stock_movements (
    product_id, movement_type, purchase_line_id, sales_line_id,
    quantity, stock_before, stock_after, movement_date
)
SELECT
    il.product_id,
    'IN',
    il.purchase_line_id,
    NULL,
    il.quantity,
    us.stock_before,
    us.stock_after,
    (SELECT purchase_date FROM new_purchase)
FROM inserted_lines il
JOIN updated_stock us ON us.product_id = il.product_id;

COMMIT;

-- ============================================================================
-- EXAMPLE 2: CASH SALE TRANSACTION
-- Business Rule:
--   - Lock product rows FOR UPDATE
--   - Verify available stock >= requested quantity (via DO block / check)
--   - Insert sales_headers (payment_type = 'Cash') & sales_lines
--   - Reduce products.current_stock
--   - Insert stock_movements (movement_type = 'OUT')
--   - Customer outstanding_balance remains unchanged
-- ============================================================================
BEGIN;

DO $$
DECLARE
    v_sale_id      INTEGER;
    v_line_id      INTEGER;
    v_prod_id      INTEGER;
    v_stock_before INTEGER;
    v_qty          INTEGER := 10;
    v_rate         NUMERIC(18, 2) := 50.00;
BEGIN
    SELECT id, current_stock
    INTO v_prod_id, v_stock_before
    FROM products
    WHERE product_code = 'PRD-001'
    FOR UPDATE;

    IF v_stock_before < v_qty THEN
        RAISE EXCEPTION 'Insufficient stock for PRD-001. Available: %, Requested: %', v_stock_before, v_qty;
    END IF;

    INSERT INTO sales_headers (
        invoice_number, sale_date, customer_id, payment_type, total_amount, created_by
    )
    VALUES (
        'SAL-2026-0001',
        CURRENT_DATE,
        (SELECT id FROM customers WHERE customer_code = 'CUST-001'),
        'Cash',
        ROUND(v_qty * v_rate, 2),
        (SELECT id FROM users WHERE username = 'admin')
    )
    RETURNING id INTO v_sale_id;

    INSERT INTO sales_lines (sale_id, product_id, quantity, selling_rate, line_amount)
    VALUES (v_sale_id, v_prod_id, v_qty, v_rate, ROUND(v_qty * v_rate, 2))
    RETURNING id INTO v_line_id;

    UPDATE products
    SET current_stock = v_stock_before - v_qty,
        updated_at    = NOW()
    WHERE id = v_prod_id;

    INSERT INTO stock_movements (
        product_id, movement_type, purchase_line_id, sales_line_id,
        quantity, stock_before, stock_after, movement_date
    )
    VALUES (
        v_prod_id, 'OUT', NULL, v_line_id,
        v_qty, v_stock_before, v_stock_before - v_qty, CURRENT_DATE
    );
END $$;

COMMIT;

-- ============================================================================
-- EXAMPLE 3: CREDIT SALE TRANSACTION
-- Business Rule:
--   - Lock product rows FOR UPDATE and customer row FOR UPDATE
--   - Verify available stock >= requested quantity
--   - Insert sales_headers (payment_type = 'Credit') & sales_lines
--   - Reduce products.current_stock & insert stock_movements ('OUT')
--   - Increase customers.outstanding_balance
-- ============================================================================
BEGIN;

DO $$
DECLARE
    v_sale_id      INTEGER;
    v_line_id      INTEGER;
    v_prod_id      INTEGER;
    v_cust_id      INTEGER;
    v_stock_before INTEGER;
    v_qty          INTEGER := 20;
    v_rate         NUMERIC(18, 2) := 58.00;
    v_total        NUMERIC(18, 2) := ROUND(v_qty * v_rate, 2);
BEGIN
    SELECT id, current_stock
    INTO v_prod_id, v_stock_before
    FROM products
    WHERE product_code = 'PRD-002'
    FOR UPDATE;

    IF v_stock_before < v_qty THEN
        RAISE EXCEPTION 'Insufficient stock for PRD-002. Available: %, Requested: %', v_stock_before, v_qty;
    END IF;

    SELECT id
    INTO v_cust_id
    FROM customers
    WHERE customer_code = 'CUST-002'
    FOR UPDATE;

    INSERT INTO sales_headers (
        invoice_number, sale_date, customer_id, payment_type, total_amount, created_by
    )
    VALUES (
        'SAL-2026-0002',
        CURRENT_DATE,
        v_cust_id,
        'Credit',
        v_total,
        (SELECT id FROM users WHERE username = 'admin')
    )
    RETURNING id INTO v_sale_id;

    INSERT INTO sales_lines (sale_id, product_id, quantity, selling_rate, line_amount)
    VALUES (v_sale_id, v_prod_id, v_qty, v_rate, v_total)
    RETURNING id INTO v_line_id;

    UPDATE products
    SET current_stock = v_stock_before - v_qty,
        updated_at    = NOW()
    WHERE id = v_prod_id;

    INSERT INTO stock_movements (
        product_id, movement_type, purchase_line_id, sales_line_id,
        quantity, stock_before, stock_after, movement_date
    )
    VALUES (
        v_prod_id, 'OUT', NULL, v_line_id,
        v_qty, v_stock_before, v_stock_before - v_qty, CURRENT_DATE
    );

    UPDATE customers
    SET outstanding_balance = outstanding_balance + v_total,
        updated_at          = NOW()
    WHERE id = v_cust_id;
END $$;

COMMIT;

-- ============================================================================
-- EXAMPLE 4: PAYMENT COLLECTION TRANSACTION
-- Business Rule:
--   - Lock customer row FOR UPDATE
--   - Verify collection_amount <= outstanding_balance
--   - Insert collections record
--   - Reduce customers.outstanding_balance
--   - Product stock remains unchanged
-- ============================================================================
BEGIN;

DO $$
DECLARE
    v_cust_id     INTEGER;
    v_outstanding NUMERIC(18, 2);
    v_amount      NUMERIC(18, 2) := 500.00;
BEGIN
    SELECT id, outstanding_balance
    INTO v_cust_id, v_outstanding
    FROM customers
    WHERE customer_code = 'CUST-002'
    FOR UPDATE;

    IF v_amount > v_outstanding THEN
        RAISE EXCEPTION 'Collection amount (%) exceeds customer outstanding balance (%)', v_amount, v_outstanding;
    END IF;

    INSERT INTO collections (
        receipt_number, collection_date, customer_id, collection_amount, payment_mode, remarks, created_by
    )
    VALUES (
        'REC-2026-0001',
        CURRENT_DATE,
        v_cust_id,
        v_amount,
        'UPI',
        'UPI Ref: 612345678901',
        (SELECT id FROM users WHERE username = 'admin')
    );

    UPDATE customers
    SET outstanding_balance = v_outstanding - v_amount,
        updated_at          = NOW()
    WHERE id = v_cust_id;
END $$;

COMMIT;
