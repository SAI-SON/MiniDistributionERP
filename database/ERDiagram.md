# Entity-Relationship Diagram — `distribution_erp`

## Mermaid ER Diagram

```mermaid
erDiagram
    users ||--o{ purchase_headers : "creates"
    users ||--o{ sales_headers : "creates"
    users ||--o{ collections : "creates"

    categories ||--o{ products : "categorizes"
    suppliers ||--o{ purchase_headers : "supplies"
    customers ||--o{ sales_headers : "purchases"
    customers ||--o{ collections : "pays"

    purchase_headers ||--|{ purchase_lines : "contains"
    products ||--o{ purchase_lines : "purchased_in"

    sales_headers ||--|{ sales_lines : "contains"
    products ||--o{ sales_lines : "sold_in"

    products ||--o{ stock_movements : "tracks"
    purchase_lines ||--|| stock_movements : "generates_IN"
    sales_lines ||--|| stock_movements : "generates_OUT"

    users {
        int id PK
        varchar username UK
        varchar password_hash
        varchar full_name
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    categories {
        int id PK
        varchar name UK
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    products {
        int id PK
        varchar product_code UK
        varchar name
        int category_id FK
        varchar unit
        numeric purchase_rate
        numeric selling_rate
        int current_stock
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    suppliers {
        int id PK
        varchar supplier_code UK
        varchar name
        varchar mobile
        varchar address
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    customers {
        int id PK
        varchar customer_code UK
        varchar shop_name
        varchar contact_person
        varchar mobile
        varchar address
        numeric outstanding_balance
        boolean is_active
        timestamptz created_at
        timestamptz updated_at
    }
    purchase_headers {
        int id PK
        varchar purchase_number UK
        date purchase_date
        int supplier_id FK
        varchar supplier_invoice_reference
        numeric total_amount
        int created_by FK
        timestamptz created_at
    }
    purchase_lines {
        int id PK
        int purchase_id FK
        int product_id FK
        int quantity
        numeric purchase_rate
        numeric line_amount
    }
    sales_headers {
        int id PK
        varchar invoice_number UK
        date sale_date
        int customer_id FK
        varchar payment_type
        numeric total_amount
        int created_by FK
        timestamptz created_at
    }
    sales_lines {
        int id PK
        int sale_id FK
        int product_id FK
        int quantity
        numeric selling_rate
        numeric line_amount
    }
    collections {
        int id PK
        varchar receipt_number UK
        date collection_date
        int customer_id FK
        numeric collection_amount
        varchar payment_mode
        varchar remarks
        int created_by FK
        timestamptz created_at
    }
    stock_movements {
        int id PK
        int product_id FK
        varchar movement_type
        int purchase_line_id FK
        int sales_line_id FK
        int quantity
        int stock_before
        int stock_after
        date movement_date
        timestamptz created_at
    }
```

## Relationship Summary

| Parent Table | Child Table | Cardinality | Foreign Key | Delete Rule |
| :--- | :--- | :--- | :--- | :--- |
| `categories` | `products` | 1 : N | `products.category_id` | `RESTRICT` |
| `suppliers` | `purchase_headers` | 1 : N | `purchase_headers.supplier_id` | `RESTRICT` |
| `purchase_headers` | `purchase_lines` | 1 : N | `purchase_lines.purchase_id` | `RESTRICT` |
| `products` | `purchase_lines` | 1 : N | `purchase_lines.product_id` | `RESTRICT` |
| `customers` | `sales_headers` | 1 : N | `sales_headers.customer_id` | `RESTRICT` |
| `sales_headers` | `sales_lines` | 1 : N | `sales_lines.sale_id` | `RESTRICT` |
| `products` | `sales_lines` | 1 : N | `sales_lines.product_id` | `RESTRICT` |
| `customers` | `collections` | 1 : N | `collections.customer_id` | `RESTRICT` |
| `products` | `stock_movements` | 1 : N | `stock_movements.product_id` | `RESTRICT` |
| `purchase_lines` | `stock_movements` | 1 : 1 (IN) | `stock_movements.purchase_line_id` | `RESTRICT` |
| `sales_lines` | `stock_movements` | 1 : 1 (OUT) | `stock_movements.sales_line_id` | `RESTRICT` |
| `users` | `purchase_headers`, `sales_headers`, `collections` | 1 : N | `created_by` | `RESTRICT` |
