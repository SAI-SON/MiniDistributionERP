-- ============================================================================
-- 05_seed_data.sql
-- Purpose : Insert realistic synthetic master data for Mini Distribution ERP.
--           - 1 Administrator (pre-hashed password, never plain text)
--           - 5 Categories
--           - 20 FMCG Products (all starting with current_stock = 0)
--           - 5 Fictional Suppliers
--           - 10 Fictional Retail Customers (all starting with outstanding = 0.00)
-- Mode    : Modifies data (INSERT).
-- Execution: Run after 04_indexes.sql on 'distribution_erp'.
-- ============================================================================

BEGIN;

-- 1. Administrator (Argon2id/BCrypt-style hash placeholder; never plain-text)
INSERT INTO users (username, password_hash, full_name, is_active)
VALUES
    ('admin', '$2a$12$KIXxQ9n8Y2z5G4r7T1u3WeO8kP6mN3vB9xL2qW4eR7tY8uI0oP1aS', 'Rajesh Kumar (Admin)', TRUE)
ON CONFLICT (username) DO NOTHING;

-- 2. Five Product Categories
INSERT INTO categories (name, is_active)
VALUES
    ('Food', TRUE),
    ('Beverages', TRUE),
    ('Personal Care', TRUE),
    ('Household Products', TRUE),
    ('Staples & Grains', TRUE)
ON CONFLICT (name) DO NOTHING;

-- 3. Twenty FMCG Products (initial current_stock = 0)
INSERT INTO products (
    product_code, name, category_id, unit, purchase_rate, selling_rate, current_stock, is_active
)
VALUES
    -- Personal Care
    ('PRD-001', 'Dove Soap',            (SELECT id FROM categories WHERE name = 'Personal Care'), 'PACK',  42.00,  50.00, 0, TRUE),
    ('PRD-002', 'Colgate Toothpaste',   (SELECT id FROM categories WHERE name = 'Personal Care'), 'PCS',   48.00,  58.00, 0, TRUE),
    ('PRD-003', 'Clinic Plus Shampoo',  (SELECT id FROM categories WHERE name = 'Personal Care'), 'BOTTLE', 95.00, 115.00, 0, TRUE),
    ('PRD-004', 'Lifebuoy Handwash',    (SELECT id FROM categories WHERE name = 'Personal Care'), 'BOTTLE', 78.00,  92.00, 0, TRUE),

    -- Food
    ('PRD-005', 'Parle-G Biscuit',      (SELECT id FROM categories WHERE name = 'Food'), 'PACK',  8.00,  10.00, 0, TRUE),
    ('PRD-006', 'Sunfeast Biscuit',     (SELECT id FROM categories WHERE name = 'Food'), 'PACK', 16.00,  20.00, 0, TRUE),
    ('PRD-007', 'Maggi 2-Minute Noodles',(SELECT id FROM categories WHERE name = 'Food'),'PACK', 11.50,  14.00, 0, TRUE),
    ('PRD-008', 'Britannia Good Day',   (SELECT id FROM categories WHERE name = 'Food'), 'PACK', 24.00,  30.00, 0, TRUE),

    -- Household Products
    ('PRD-009', 'Surf Excel',           (SELECT id FROM categories WHERE name = 'Household Products'), 'PACK', 110.00, 130.00, 0, TRUE),
    ('PRD-010', 'Vim Dishwash Gel',     (SELECT id FROM categories WHERE name = 'Household Products'), 'BOTTLE', 85.00, 102.00, 0, TRUE),
    ('PRD-011', 'Harpic Toilet Cleaner',(SELECT id FROM categories WHERE name = 'Household Products'), 'BOTTLE', 74.00,  90.00, 0, TRUE),
    ('PRD-012', 'Lizol Floor Cleaner',  (SELECT id FROM categories WHERE name = 'Household Products'), 'BOTTLE', 96.00, 115.00, 0, TRUE),

    -- Staples & Grains
    ('PRD-013', 'Tata Salt',            (SELECT id FROM categories WHERE name = 'Staples & Grains'), 'KG',  22.00,  28.00, 0, TRUE),
    ('PRD-014', 'Aashirvaad Atta',      (SELECT id FROM categories WHERE name = 'Staples & Grains'), 'BAG', 215.00, 250.00, 0, TRUE),
    ('PRD-015', 'Fortune Sunflower Oil',(SELECT id FROM categories WHERE name = 'Staples & Grains'), 'LITRE',122.00, 140.00, 0, TRUE),
    ('PRD-016', 'India Gate Basmati',   (SELECT id FROM categories WHERE name = 'Staples & Grains'), 'BAG', 390.00, 445.00, 0, TRUE),

    -- Beverages
    ('PRD-017', 'Tata Tea Gold',        (SELECT id FROM categories WHERE name = 'Beverages'), 'PACK', 120.00, 145.00, 0, TRUE),
    ('PRD-018', 'Bru Instant Coffee',   (SELECT id FROM categories WHERE name = 'Beverages'), 'JAR',  155.00, 185.00, 0, TRUE),
    ('PRD-019', 'Real Mango Juice',     (SELECT id FROM categories WHERE name = 'Beverages'), 'PACK',  92.00, 110.00, 0, TRUE),
    ('PRD-020', 'Bisleri Mineral Water',(SELECT id FROM categories WHERE name = 'Beverages'), 'CASE', 140.00, 170.00, 0, TRUE)
ON CONFLICT (product_code) DO NOTHING;

-- 4. Five Fictional Suppliers
INSERT INTO suppliers (supplier_code, name, mobile, address, is_active)
VALUES
    ('SUP-001', 'Kaveri FMCG Distributors Pvt Ltd',   '9840100101', '14 Industrial Estate, Guindy, Chennai', TRUE),
    ('SUP-002', 'Narmada Consumer Goods Agencies',   '9840100102', '27 Market Road, Ambattur, Chennai', TRUE),
    ('SUP-003', 'Deccan Wholesale Supply Co',        '9840100103', '88 Logistics Park, Sriperumbudur, TN', TRUE),
    ('SUP-004', 'Sunrise Beverages & Foods Depot',   '9840100104', '52 GST Road, Tambaram, Chennai', TRUE),
    ('SUP-005', 'Vindhya Home Care Enterprises',     '9840100105', '19 Bypass Road, Maduravoyal, Chennai', TRUE)
ON CONFLICT (supplier_code) DO NOTHING;

-- 5. Ten Fictional Retail Customers (initial outstanding_balance = 0.00)
INSERT INTO customers (
    customer_code, shop_name, contact_person, mobile, address, outstanding_balance, is_active
)
VALUES
    ('CUST-001', 'Sri Lakshmi Super Market',   'Senthil Nathan',  '9841200201', '12 Gandhi Nagar, Adyar, Chennai', 0.00, TRUE),
    ('CUST-002', 'Anandha Provision Store',    'Murugan V',       '9841200202', '45 Bazaar Street, Mylapore, Chennai', 0.00, TRUE),
    ('CUST-003', 'Green Valley Mini Mart',     'Karthik Raja',    '9841200203', '88 2nd Avenue, Anna Nagar, Chennai', 0.00, TRUE),
    ('CUST-004', 'Metro Daily Needs',          'Arun Prakash',    '9841200204', '19 Velachery Main Rd, Velachery, Chennai', 0.00, TRUE),
    ('CUST-005', 'Karpagam General Stores',    'Meenakshi S',     '9841200205', '63 West Masi Street, Madurai', 0.00, TRUE),
    ('CUST-006', 'Balaji Kirana & Traders',    'Prakash Rao',     '9841200206', '77 Avinashi Road, Coimbatore', 0.00, TRUE),
    ('CUST-007', 'Royal Choice Hyper Mart',    'Imran Khan',      '9841200207', '31 Thillai Nagar, Trichy', 0.00, TRUE),
    ('CUST-008', 'Valliappan Department Store','Saravanan K',     '9841200208', '104 Omalur Main Rd, Salem', 0.00, TRUE),
    ('CUST-009', 'City Fresh Mart',            'Deepak Sharma',   '9841200209', '22 ECR Road, Thiruvanmiyur, Chennai', 0.00, TRUE),
    ('CUST-010', 'Nethaji Retail Mart',        'Vigneshwaran M',  '9841200210', '91 Mount Road, Teynampet, Chennai', 0.00, TRUE)
ON CONFLICT (customer_code) DO NOTHING;

COMMIT;
