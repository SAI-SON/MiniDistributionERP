-- ============================================================================
-- 07_report_queries.sql
-- Purpose : Operational, management report, and reconciliation SELECT queries.
-- Mode    : READ-ONLY (contains only SELECT statements).
-- Execution: Run on 'distribution_erp'.
-- ============================================================================

-- 1. View all active products
SELECT
    p.id,
    p.product_code,
    p.name,
    c.name AS category_name,
    p.unit,
    p.purchase_rate,
    p.selling_rate,
    p.current_stock
FROM products p
JOIN categories c ON c.id = p.category_id
WHERE p.is_active = TRUE
ORDER BY p.name;

-- 2. View products by category (parameterized example: 'Personal Care')
SELECT
    c.name AS category_name,
    p.product_code,
    p.name AS product_name,
    p.unit,
    p.purchase_rate,
    p.selling_rate,
    p.current_stock
FROM products p
JOIN categories c ON c.id = p.category_id
WHERE c.name = 'Personal Care'
  AND p.is_active = TRUE
ORDER BY p.name;

-- 3. View available stock (products with current_stock > 0)
SELECT
    p.product_code,
    p.name,
    c.name AS category_name,
    p.unit,
    p.current_stock,
    ROUND(p.current_stock * p.purchase_rate, 2) AS stock_cost_value
FROM products p
JOIN categories c ON c.id = p.category_id
WHERE p.current_stock > 0
ORDER BY p.current_stock DESC, p.name;

-- 4. View out-of-stock products
SELECT
    p.product_code,
    p.name,
    c.name AS category_name,
    p.unit,
    p.current_stock
FROM products p
JOIN categories c ON c.id = p.category_id
WHERE p.is_active = TRUE
  AND p.current_stock = 0
ORDER BY p.name;

-- 5. View purchase history
SELECT
    ph.purchase_number,
    ph.purchase_date,
    s.supplier_code,
    s.name AS supplier_name,
    ph.supplier_invoice_reference,
    ph.total_amount,
    u.username AS created_by_user,
    ph.created_at
FROM purchase_headers ph
JOIN suppliers s ON s.id = ph.supplier_id
JOIN users u ON u.id = ph.created_by
ORDER BY ph.purchase_date DESC, ph.id DESC;

-- 6. View sales history
SELECT
    sh.invoice_number,
    sh.sale_date,
    c.customer_code,
    c.shop_name,
    sh.payment_type,
    sh.total_amount,
    u.username AS created_by_user,
    sh.created_at
FROM sales_headers sh
JOIN customers c ON c.id = sh.customer_id
JOIN users u ON u.id = sh.created_by
ORDER BY sh.sale_date DESC, sh.id DESC;

-- 7. View cash sales
SELECT
    sh.invoice_number,
    sh.sale_date,
    c.shop_name,
    sh.total_amount,
    sh.created_at
FROM sales_headers sh
JOIN customers c ON c.id = sh.customer_id
WHERE sh.payment_type = 'Cash'
ORDER BY sh.sale_date DESC, sh.id DESC;

-- 8. View credit sales
SELECT
    sh.invoice_number,
    sh.sale_date,
    c.shop_name,
    sh.total_amount,
    sh.created_at
FROM sales_headers sh
JOIN customers c ON c.id = sh.customer_id
WHERE sh.payment_type = 'Credit'
ORDER BY sh.sale_date DESC, sh.id DESC;

-- 9. View customer outstanding balances (non-zero balances first)
SELECT
    customer_code,
    shop_name,
    contact_person,
    mobile,
    outstanding_balance
FROM customers
WHERE is_active = TRUE
  AND outstanding_balance > 0
ORDER BY outstanding_balance DESC, shop_name;

-- 10. View collection history
SELECT
    col.receipt_number,
    col.collection_date,
    c.customer_code,
    c.shop_name,
    col.collection_amount,
    col.payment_mode,
    col.remarks,
    u.username AS created_by_user,
    col.created_at
FROM collections col
JOIN customers c ON c.id = col.customer_id
JOIN users u ON u.id = col.created_by
ORDER BY col.collection_date DESC, col.id DESC;

-- 11. View stock movement history
SELECT
    sm.id AS movement_id,
    sm.movement_date,
    p.product_code,
    p.name AS product_name,
    sm.movement_type,
    sm.quantity,
    sm.stock_before,
    sm.stock_after,
    sm.purchase_line_id,
    sm.sales_line_id,
    sm.created_at
FROM stock_movements sm
JOIN products p ON p.id = sm.product_id
ORDER BY sm.movement_date DESC, sm.id DESC;

-- 12. View today's total sales
SELECT
    CURRENT_DATE AS report_date,
    COUNT(*) AS invoice_count,
    COALESCE(SUM(total_amount), 0.00) AS todays_total_sales,
    COALESCE(SUM(CASE WHEN payment_type = 'Cash' THEN total_amount ELSE 0 END), 0.00) AS todays_cash_sales,
    COALESCE(SUM(CASE WHEN payment_type = 'Credit' THEN total_amount ELSE 0 END), 0.00) AS todays_credit_sales
FROM sales_headers
WHERE sale_date = CURRENT_DATE;

-- 13. View today's total purchases
SELECT
    CURRENT_DATE AS report_date,
    COUNT(*) AS purchase_count,
    COALESCE(SUM(total_amount), 0.00) AS todays_total_purchases
FROM purchase_headers
WHERE purchase_date = CURRENT_DATE;

-- 14. View weekly sales summary (last 7 days grouped by date)
SELECT
    sale_date,
    COUNT(*) AS invoice_count,
    COALESCE(SUM(CASE WHEN payment_type = 'Cash' THEN total_amount ELSE 0 END), 0.00) AS cash_sales,
    COALESCE(SUM(CASE WHEN payment_type = 'Credit' THEN total_amount ELSE 0 END), 0.00) AS credit_sales,
    COALESCE(SUM(total_amount), 0.00) AS total_sales
FROM sales_headers
WHERE sale_date >= CURRENT_DATE - INTERVAL '6 days'
GROUP BY sale_date
ORDER BY sale_date DESC;

-- 15. View total customer outstanding
SELECT
    COUNT(*) FILTER (WHERE outstanding_balance > 0) AS customers_with_due,
    COALESCE(SUM(outstanding_balance), 0.00) AS total_customer_outstanding
FROM customers;

-- 16. View total active products
SELECT
    COUNT(*) AS total_active_products,
    COALESCE(SUM(current_stock), 0) AS total_units_in_warehouse
FROM products
WHERE is_active = TRUE;

-- 17. View recent transactions (unified feed of purchases, sales, collections)
SELECT *
FROM (
    SELECT
        'PURCHASE'::VARCHAR(15) AS txn_type,
        ph.purchase_number AS reference_no,
        ph.purchase_date AS txn_date,
        s.name AS party_name,
        ph.total_amount AS amount,
        ph.created_at
    FROM purchase_headers ph
    JOIN suppliers s ON s.id = ph.supplier_id

    UNION ALL

    SELECT
        ('SALE-' || UPPER(sh.payment_type))::VARCHAR(15) AS txn_type,
        sh.invoice_number AS reference_no,
        sh.sale_date AS txn_date,
        c.shop_name AS party_name,
        sh.total_amount AS amount,
        sh.created_at
    FROM sales_headers sh
    JOIN customers c ON c.id = sh.customer_id

    UNION ALL

    SELECT
        'COLLECTION'::VARCHAR(15) AS txn_type,
        col.receipt_number AS reference_no,
        col.collection_date AS txn_date,
        c.shop_name AS party_name,
        col.collection_amount AS amount,
        col.created_at
    FROM collections col
    JOIN customers c ON c.id = col.customer_id
) recent
ORDER BY created_at DESC
LIMIT 25;

-- 18. Purchase register with date and supplier filters
SELECT
    ph.purchase_number,
    ph.purchase_date,
    s.supplier_code,
    s.name AS supplier_name,
    p.product_code,
    p.name AS product_name,
    pl.quantity,
    pl.purchase_rate,
    pl.line_amount
FROM purchase_headers ph
JOIN suppliers s ON s.id = ph.supplier_id
JOIN purchase_lines pl ON pl.purchase_id = ph.id
JOIN products p ON p.id = pl.product_id
WHERE ph.purchase_date BETWEEN CURRENT_DATE - INTERVAL '30 days' AND CURRENT_DATE
  AND s.supplier_code = 'SUP-001'
ORDER BY ph.purchase_date DESC, ph.purchase_number, pl.id;

-- 19. Sales register with date and customer filters
SELECT
    sh.invoice_number,
    sh.sale_date,
    sh.payment_type,
    c.customer_code,
    c.shop_name,
    p.product_code,
    p.name AS product_name,
    sl.quantity,
    sl.selling_rate,
    sl.line_amount
FROM sales_headers sh
JOIN customers c ON c.id = sh.customer_id
JOIN sales_lines sl ON sl.sale_id = sh.id
JOIN products p ON p.id = sl.product_id
WHERE sh.sale_date BETWEEN CURRENT_DATE - INTERVAL '30 days' AND CURRENT_DATE
  AND c.customer_code = 'CUST-001'
ORDER BY sh.sale_date DESC, sh.invoice_number, sl.id;

-- 20. Current stock report
SELECT
    c.name AS category_name,
    p.product_code,
    p.name AS product_name,
    p.unit,
    p.purchase_rate,
    p.selling_rate,
    p.current_stock,
    ROUND(p.current_stock * p.purchase_rate, 2) AS valuation_at_cost,
    ROUND(p.current_stock * p.selling_rate, 2) AS valuation_at_selling
FROM products p
JOIN categories c ON c.id = p.category_id
WHERE p.is_active = TRUE
ORDER BY c.name, p.name;

-- 21. Customer outstanding report
SELECT
    c.customer_code,
    c.shop_name,
    c.contact_person,
    c.mobile,
    COALESCE(s.total_credit_sales, 0.00) AS total_credit_sales,
    COALESCE(col.total_collections, 0.00) AS total_collections,
    c.outstanding_balance
FROM customers c
LEFT JOIN (
    SELECT customer_id, SUM(total_amount) AS total_credit_sales
    FROM sales_headers
    WHERE payment_type = 'Credit'
    GROUP BY customer_id
) s ON s.customer_id = c.id
LEFT JOIN (
    SELECT customer_id, SUM(collection_amount) AS total_collections
    FROM collections
    GROUP BY customer_id
) col ON col.customer_id = c.id
WHERE c.is_active = TRUE
ORDER BY c.outstanding_balance DESC, c.shop_name;

-- 22. Collection register
SELECT
    col.receipt_number,
    col.collection_date,
    c.customer_code,
    c.shop_name,
    col.payment_mode,
    col.collection_amount,
    col.remarks,
    u.full_name AS collected_by
FROM collections col
JOIN customers c ON c.id = col.customer_id
JOIN users u ON u.id = col.created_by
WHERE col.collection_date BETWEEN CURRENT_DATE - INTERVAL '30 days' AND CURRENT_DATE
ORDER BY col.collection_date DESC, col.id DESC;

-- ============================================================================
-- RECONCILIATION QUERIES
-- Verify that stored balances match historical transaction ledgers.
-- ============================================================================

-- A. Stock Reconciliation: products.current_stock vs SUM(IN) - SUM(OUT)
SELECT
    p.id,
    p.product_code,
    p.name,
    p.current_stock AS stored_stock,
    COALESCE(SUM(CASE WHEN sm.movement_type = 'IN'  THEN sm.quantity ELSE 0 END), 0) AS total_in,
    COALESCE(SUM(CASE WHEN sm.movement_type = 'OUT' THEN sm.quantity ELSE 0 END), 0) AS total_out,
    COALESCE(SUM(CASE WHEN sm.movement_type = 'IN'  THEN sm.quantity ELSE -sm.quantity END), 0) AS ledger_stock,
    p.current_stock - COALESCE(SUM(CASE WHEN sm.movement_type = 'IN' THEN sm.quantity ELSE -sm.quantity END), 0) AS discrepancy
FROM products p
LEFT JOIN stock_movements sm ON sm.product_id = p.id
GROUP BY p.id, p.product_code, p.name, p.current_stock
ORDER BY discrepancy DESC, p.product_code;

-- B. Customer Outstanding Reconciliation:
--    customers.outstanding_balance vs (SUM(Credit Sales) - SUM(Collections))
SELECT
    c.id,
    c.customer_code,
    c.shop_name,
    c.outstanding_balance AS stored_outstanding,
    COALESCE(cs.total_credit, 0.00) AS total_credit_sales,
    COALESCE(cl.total_collected, 0.00) AS total_collections,
    (COALESCE(cs.total_credit, 0.00) - COALESCE(cl.total_collected, 0.00)) AS calculated_outstanding,
    c.outstanding_balance - (COALESCE(cs.total_credit, 0.00) - COALESCE(cl.total_collected, 0.00)) AS discrepancy
FROM customers c
LEFT JOIN (
    SELECT customer_id, SUM(total_amount) AS total_credit
    FROM sales_headers
    WHERE payment_type = 'Credit'
    GROUP BY customer_id
) cs ON cs.customer_id = c.id
LEFT JOIN (
    SELECT customer_id, SUM(collection_amount) AS total_collected
    FROM collections
    GROUP BY customer_id
) cl ON cl.customer_id = c.id
ORDER BY discrepancy DESC, c.customer_code;
