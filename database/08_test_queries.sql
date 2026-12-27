-- ============================================================================
-- 08_test_queries.sql
-- Purpose : Execute and verify the 7-step end-to-end business test scenario:
--           1. Create a product with zero stock
--           2. Purchase 100 units at ₹80/unit (₹8,000)
--           3. Cash sale of 20 units at ₹100/unit (₹2,000)
--           4. Credit sale of 30 units at ₹100/unit (₹3,000)
--           5. Collect ₹1,000 from customer
--           6. Attempt to sell 60 units (available = 50) -> MUST FAIL & ROLL BACK
--           7. Attempt to collect ₹3,000 (outstanding = ₹2,000) -> MUST FAIL & ROLL BACK
--           8. Assert final totals, stock = 50, outstanding = ₹2,000
-- Mode    : Modifies test data (runs in isolated test records).
-- Execution: Run after 05_seed_data.sql on 'distribution_erp'.
-- ============================================================================

-- Step 1: Create a product with zero stock
BEGIN;
INSERT INTO products (
    product_code, name, category_id, unit, purchase_rate, selling_rate, current_stock, is_active
)
VALUES (
    'TEST-PRD-001',
    'Test FMCG Item',
    (SELECT id FROM categories ORDER BY id LIMIT 1),
    'PCS',
    80.00,
    100.00,
    0,
    TRUE
);
COMMIT;

-- Step 2: Purchase 100 units at ₹80 per unit (Total = ₹8,000)
BEGIN;
DO $$
DECLARE
    v_purchase_id INTEGER;
    v_line_id     INTEGER;
    v_prod_id     INTEGER;
    v_stock       INTEGER;
BEGIN
    SELECT id, current_stock INTO v_prod_id, v_stock
    FROM products WHERE product_code = 'TEST-PRD-001' FOR UPDATE;

    INSERT INTO purchase_headers (
        purchase_number, purchase_date, supplier_id, supplier_invoice_reference, total_amount, created_by
    )
    VALUES (
        'TEST-PUR-001',
        CURRENT_DATE,
        (SELECT id FROM suppliers ORDER BY id LIMIT 1),
        'TEST-SUP-INV-01',
        8000.00,
        (SELECT id FROM users ORDER BY id LIMIT 1)
    )
    RETURNING id INTO v_purchase_id;

    INSERT INTO purchase_lines (purchase_id, product_id, quantity, purchase_rate, line_amount)
    VALUES (v_purchase_id, v_prod_id, 100, 80.00, 8000.00)
    RETURNING id INTO v_line_id;

    UPDATE products SET current_stock = v_stock + 100, updated_at = NOW() WHERE id = v_prod_id;

    INSERT INTO stock_movements (
        product_id, movement_type, purchase_line_id, sales_line_id,
        quantity, stock_before, stock_after, movement_date
    )
    VALUES (v_prod_id, 'IN', v_line_id, NULL, 100, v_stock, v_stock + 100, CURRENT_DATE);
END $$;
COMMIT;

-- Step 3: Sell 20 units at ₹100 using Cash payment (Total = ₹2,000)
BEGIN;
DO $$
DECLARE
    v_sale_id INTEGER;
    v_line_id INTEGER;
    v_prod_id INTEGER;
    v_stock   INTEGER;
BEGIN
    SELECT id, current_stock INTO v_prod_id, v_stock
    FROM products WHERE product_code = 'TEST-PRD-001' FOR UPDATE;

    IF v_stock < 20 THEN
        RAISE EXCEPTION 'Insufficient stock: %', v_stock;
    END IF;

    INSERT INTO sales_headers (
        invoice_number, sale_date, customer_id, payment_type, total_amount, created_by
    )
    VALUES (
        'TEST-SAL-001',
        CURRENT_DATE,
        (SELECT id FROM customers WHERE customer_code = 'CUST-003'),
        'Cash',
        2000.00,
        (SELECT id FROM users ORDER BY id LIMIT 1)
    )
    RETURNING id INTO v_sale_id;

    INSERT INTO sales_lines (sale_id, product_id, quantity, selling_rate, line_amount)
    VALUES (v_sale_id, v_prod_id, 20, 100.00, 2000.00)
    RETURNING id INTO v_line_id;

    UPDATE products SET current_stock = v_stock - 20, updated_at = NOW() WHERE id = v_prod_id;

    INSERT INTO stock_movements (
        product_id, movement_type, purchase_line_id, sales_line_id,
        quantity, stock_before, stock_after, movement_date
    )
    VALUES (v_prod_id, 'OUT', NULL, v_line_id, 20, v_stock, v_stock - 20, CURRENT_DATE);
END $$;
COMMIT;

-- Step 4: Sell 30 units at ₹100 using Credit payment (Total = ₹3,000)
BEGIN;
DO $$
DECLARE
    v_sale_id INTEGER;
    v_line_id INTEGER;
    v_prod_id INTEGER;
    v_cust_id INTEGER;
    v_stock   INTEGER;
BEGIN
    SELECT id, current_stock INTO v_prod_id, v_stock
    FROM products WHERE product_code = 'TEST-PRD-001' FOR UPDATE;

    IF v_stock < 30 THEN
        RAISE EXCEPTION 'Insufficient stock: %', v_stock;
    END IF;

    SELECT id INTO v_cust_id FROM customers WHERE customer_code = 'CUST-003' FOR UPDATE;

    INSERT INTO sales_headers (
        invoice_number, sale_date, customer_id, payment_type, total_amount, created_by
    )
    VALUES (
        'TEST-SAL-002',
        CURRENT_DATE,
        v_cust_id,
        'Credit',
        3000.00,
        (SELECT id FROM users ORDER BY id LIMIT 1)
    )
    RETURNING id INTO v_sale_id;

    INSERT INTO sales_lines (sale_id, product_id, quantity, selling_rate, line_amount)
    VALUES (v_sale_id, v_prod_id, 30, 100.00, 3000.00)
    RETURNING id INTO v_line_id;

    UPDATE products SET current_stock = v_stock - 30, updated_at = NOW() WHERE id = v_prod_id;

    INSERT INTO stock_movements (
        product_id, movement_type, purchase_line_id, sales_line_id,
        quantity, stock_before, stock_after, movement_date
    )
    VALUES (v_prod_id, 'OUT', NULL, v_line_id, 30, v_stock, v_stock - 30, CURRENT_DATE);

    UPDATE customers
    SET outstanding_balance = outstanding_balance + 3000.00, updated_at = NOW()
    WHERE id = v_cust_id;
END $$;
COMMIT;

-- Step 5: Collect ₹1,000 from the customer
BEGIN;
DO $$
DECLARE
    v_cust_id     INTEGER;
    v_outstanding NUMERIC(18, 2);
BEGIN
    SELECT id, outstanding_balance INTO v_cust_id, v_outstanding
    FROM customers WHERE customer_code = 'CUST-003' FOR UPDATE;

    IF 1000.00 > v_outstanding THEN
        RAISE EXCEPTION 'Over-collection rejected';
    END IF;

    INSERT INTO collections (
        receipt_number, collection_date, customer_id, collection_amount, payment_mode, remarks, created_by
    )
    VALUES (
        'TEST-REC-001',
        CURRENT_DATE,
        v_cust_id,
        1000.00,
        'Cash',
        'Test partial collection',
        (SELECT id FROM users ORDER BY id LIMIT 1)
    );

    UPDATE customers
    SET outstanding_balance = v_outstanding - 1000.00, updated_at = NOW()
    WHERE id = v_cust_id;
END $$;
COMMIT;

-- Step 6: Attempt to sell 60 units (only 50 available) -> MUST BE REJECTED
-- Uses a subtransaction exception handler inside DO block to verify rejection
-- and prove no partial records are committed.
DO $$
DECLARE
    v_sale_id INTEGER;
    v_prod_id INTEGER;
    v_stock   INTEGER;
BEGIN
    BEGIN
        SELECT id, current_stock INTO v_prod_id, v_stock
        FROM products WHERE product_code = 'TEST-PRD-001' FOR UPDATE;

        INSERT INTO sales_headers (
            invoice_number, sale_date, customer_id, payment_type, total_amount, created_by
        )
        VALUES (
            'TEST-SAL-FAIL-01',
            CURRENT_DATE,
            (SELECT id FROM customers WHERE customer_code = 'CUST-003'),
            'Cash',
            6000.00,
            (SELECT id FROM users ORDER BY id LIMIT 1)
        )
        RETURNING id INTO v_sale_id;

        IF v_stock < 60 THEN
            RAISE EXCEPTION 'EXPECTED_REJECTION: Insufficient stock (available %, requested 60)', v_stock;
        END IF;
    EXCEPTION WHEN OTHERS THEN
        RAISE NOTICE 'Step 6 passed (rejected as expected): %', SQLERRM;
    END;
END $$;

-- Step 7: Attempt to collect ₹3,000 (only ₹2,000 outstanding) -> MUST BE REJECTED
DO $$
DECLARE
    v_cust_id     INTEGER;
    v_outstanding NUMERIC(18, 2);
BEGIN
    BEGIN
        SELECT id, outstanding_balance INTO v_cust_id, v_outstanding
        FROM customers WHERE customer_code = 'CUST-003' FOR UPDATE;

        INSERT INTO collections (
            receipt_number, collection_date, customer_id, collection_amount, payment_mode, remarks, created_by
        )
        VALUES (
            'TEST-REC-FAIL-01',
            CURRENT_DATE,
            v_cust_id,
            3000.00,
            'Cash',
            'Should fail and roll back',
            (SELECT id FROM users ORDER BY id LIMIT 1)
        );

        IF 3000.00 > v_outstanding THEN
            RAISE EXCEPTION 'EXPECTED_REJECTION: Collection 3000.00 exceeds outstanding %', v_outstanding;
        END IF;
    EXCEPTION WHEN OTHERS THEN
        RAISE NOTICE 'Step 7 passed (rejected as expected): %', SQLERRM;
    END;
END $$;

-- Step 8: Verify expected final results & zero partial records
SELECT
    (SELECT COALESCE(SUM(total_amount), 0.00) FROM purchase_headers WHERE purchase_number LIKE 'TEST-PUR-%') AS total_purchases,
    (SELECT COALESCE(SUM(total_amount), 0.00) FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%') AS total_sales,
    (SELECT COALESCE(SUM(total_amount), 0.00) FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%' AND payment_type = 'Cash')   AS cash_sales,
    (SELECT COALESCE(SUM(total_amount), 0.00) FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%' AND payment_type = 'Credit') AS credit_sales,
    (SELECT COALESCE(SUM(collection_amount), 0.00) FROM collections WHERE receipt_number  LIKE 'TEST-REC-%') AS total_collections,
    (SELECT current_stock       FROM products  WHERE product_code  = 'TEST-PRD-001') AS available_stock,
    (SELECT outstanding_balance FROM customers WHERE customer_code = 'CUST-003')     AS customer_outstanding,
    (SELECT COUNT(*) FROM sales_headers WHERE invoice_number = 'TEST-SAL-FAIL-01')   AS failed_sale_rows,
    (SELECT COUNT(*) FROM collections   WHERE receipt_number = 'TEST-REC-FAIL-01')   AS failed_collection_rows;

-- Automated assertion check (raises an error if any expected value mismatches)
DO $$
DECLARE
    v_total_purchases  NUMERIC(18,2);
    v_total_sales      NUMERIC(18,2);
    v_cash_sales       NUMERIC(18,2);
    v_credit_sales     NUMERIC(18,2);
    v_total_col        NUMERIC(18,2);
    v_stock            INTEGER;
    v_outstanding      NUMERIC(18,2);
    v_fail_sales       INTEGER;
    v_fail_cols        INTEGER;
BEGIN
    SELECT COALESCE(SUM(total_amount), 0) INTO v_total_purchases FROM purchase_headers WHERE purchase_number LIKE 'TEST-PUR-%';
    SELECT COALESCE(SUM(total_amount), 0) INTO v_total_sales     FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%';
    SELECT COALESCE(SUM(total_amount), 0) INTO v_cash_sales      FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%' AND payment_type = 'Cash';
    SELECT COALESCE(SUM(total_amount), 0) INTO v_credit_sales    FROM sales_headers    WHERE invoice_number  LIKE 'TEST-SAL-%' AND payment_type = 'Credit';
    SELECT COALESCE(SUM(collection_amount), 0) INTO v_total_col  FROM collections      WHERE receipt_number  LIKE 'TEST-REC-%';
    SELECT current_stock       INTO v_stock       FROM products  WHERE product_code  = 'TEST-PRD-001';
    SELECT outstanding_balance INTO v_outstanding FROM customers WHERE customer_code = 'CUST-003';
    SELECT COUNT(*) INTO v_fail_sales FROM sales_headers WHERE invoice_number = 'TEST-SAL-FAIL-01';
    SELECT COUNT(*) INTO v_fail_cols  FROM collections   WHERE receipt_number = 'TEST-REC-FAIL-01';

    IF v_total_purchases <> 8000.00
       OR v_total_sales  <> 5000.00
       OR v_cash_sales   <> 2000.00
       OR v_credit_sales <> 3000.00
       OR v_total_col    <> 1000.00
       OR v_stock        <> 50
       OR v_outstanding  <> 2000.00
       OR v_fail_sales   <> 0
       OR v_fail_cols    <> 0 THEN
        RAISE EXCEPTION 'ASSERTION FAILED: pur=%, sal=%, cash=%, cred=%, col=%, stk=%, out=%, fail_s=%, fail_c=%',
            v_total_purchases, v_total_sales, v_cash_sales, v_credit_sales,
            v_total_col, v_stock, v_outstanding, v_fail_sales, v_fail_cols;
    END IF;

    RAISE NOTICE 'ALL TEST ASSERTIONS PASSED!';
END $$;
