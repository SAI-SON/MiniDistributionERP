using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace DistributionERP.Migrations;

/// <inheritdoc />
public partial class _20261227185920_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "categories",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_categories", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "customers",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                customer_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                shop_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                contact_person = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                mobile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                outstanding_balance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_customers", x => x.id);
                table.CheckConstraint("ck_customers_outstanding", "outstanding_balance >= 0");
            });

        migrationBuilder.CreateTable(
            name: "suppliers",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                supplier_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                mobile = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_suppliers", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                password_hash = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                full_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                token_version = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
                table.CheckConstraint("ck_users_token_version", "token_version >= 0");
            });

        migrationBuilder.CreateTable(
            name: "products",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                category_id = table.Column<int>(type: "integer", nullable: false),
                unit = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                purchase_rate = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                selling_rate = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                current_stock = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_products", x => x.id);
                table.CheckConstraint("ck_products_purchase_rate", "purchase_rate >= 0");
                table.CheckConstraint("ck_products_selling_rate", "selling_rate >= 0");
                table.CheckConstraint("ck_products_stock", "current_stock >= 0");
                table.ForeignKey(
                    name: "FK_products_categories_category_id",
                    column: x => x.category_id,
                    principalTable: "categories",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "collections",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                receipt_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                collection_date = table.Column<DateOnly>(type: "date", nullable: false),
                customer_id = table.Column<int>(type: "integer", nullable: false),
                collection_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                outstanding_before = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                outstanding_after = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                payment_mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                remarks = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                created_by = table.Column<int>(type: "integer", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_collections", x => x.id);
                table.CheckConstraint("ck_collections_amount", "collection_amount > 0");
                table.CheckConstraint("ck_collections_outstanding", "outstanding_before >= collection_amount AND outstanding_after >= 0 AND outstanding_after = outstanding_before - collection_amount");
                table.CheckConstraint("ck_collections_payment_mode", "payment_mode IN ('Cash', 'UPI', 'Bank Transfer')");
                table.CheckConstraint("ck_collections_request_id", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                table.ForeignKey(
                    name: "FK_collections_customers_customer_id",
                    column: x => x.customer_id,
                    principalTable: "customers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_collections_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "purchase_headers",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                purchase_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                purchase_date = table.Column<DateOnly>(type: "date", nullable: false),
                supplier_id = table.Column<int>(type: "integer", nullable: false),
                supplier_invoice_reference = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                created_by = table.Column<int>(type: "integer", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchase_headers", x => x.id);
                table.CheckConstraint("ck_purchase_headers_request_id", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                table.CheckConstraint("ck_purchase_headers_total", "total_amount >= 0");
                table.ForeignKey(
                    name: "FK_purchase_headers_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_headers_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "sales_headers",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                invoice_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                sale_date = table.Column<DateOnly>(type: "date", nullable: false),
                customer_id = table.Column<int>(type: "integer", nullable: false),
                payment_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                total_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                created_by = table.Column<int>(type: "integer", nullable: false),
                request_id = table.Column<Guid>(type: "uuid", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sales_headers", x => x.id);
                table.CheckConstraint("ck_sales_headers_payment_type", "payment_type IN ('Cash', 'Credit')");
                table.CheckConstraint("ck_sales_headers_request_id", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                table.CheckConstraint("ck_sales_headers_total", "total_amount >= 0");
                table.ForeignKey(
                    name: "FK_sales_headers_customers_customer_id",
                    column: x => x.customer_id,
                    principalTable: "customers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sales_headers_users_created_by",
                    column: x => x.created_by,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "purchase_lines",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                purchase_id = table.Column<int>(type: "integer", nullable: false),
                product_id = table.Column<int>(type: "integer", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                purchase_rate = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                line_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_purchase_lines", x => x.id);
                table.CheckConstraint("ck_purchase_lines_amount", "line_amount = quantity * purchase_rate");
                table.CheckConstraint("ck_purchase_lines_quantity", "quantity > 0");
                table.CheckConstraint("ck_purchase_lines_rate", "purchase_rate >= 0");
                table.ForeignKey(
                    name: "FK_purchase_lines_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_purchase_lines_purchase_headers_purchase_id",
                    column: x => x.purchase_id,
                    principalTable: "purchase_headers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "sales_lines",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                sale_id = table.Column<int>(type: "integer", nullable: false),
                product_id = table.Column<int>(type: "integer", nullable: false),
                quantity = table.Column<int>(type: "integer", nullable: false),
                selling_rate = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                line_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sales_lines", x => x.id);
                table.CheckConstraint("ck_sales_lines_amount", "line_amount = quantity * selling_rate");
                table.CheckConstraint("ck_sales_lines_quantity", "quantity > 0");
                table.CheckConstraint("ck_sales_lines_rate", "selling_rate >= 0");
                table.ForeignKey(
                    name: "FK_sales_lines_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_sales_lines_sales_headers_sale_id",
                    column: x => x.sale_id,
                    principalTable: "sales_headers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "stock_movements",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                product_id = table.Column<int>(type: "integer", nullable: false),
                movement_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                purchase_line_id = table.Column<int>(type: "integer", nullable: true),
                sales_line_id = table.Column<int>(type: "integer", nullable: true),
                quantity = table.Column<int>(type: "integer", nullable: false),
                stock_before = table.Column<int>(type: "integer", nullable: false),
                stock_after = table.Column<int>(type: "integer", nullable: false),
                movement_date = table.Column<DateOnly>(type: "date", nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_stock_movements", x => x.id);
                table.CheckConstraint("ck_stock_movements_balance", "stock_before >= 0 AND stock_after >= 0");
                table.CheckConstraint("ck_stock_movements_calculation", "(movement_type = 'IN'\n AND stock_after = stock_before + quantity)\nOR\n(movement_type = 'OUT'\n AND stock_after = stock_before - quantity)");
                table.CheckConstraint("ck_stock_movements_quantity", "quantity > 0");
                table.CheckConstraint("ck_stock_movements_reference", "(movement_type = 'IN'\n AND purchase_line_id IS NOT NULL\n AND sales_line_id IS NULL)\nOR\n(movement_type = 'OUT'\n AND sales_line_id IS NOT NULL\n AND purchase_line_id IS NULL)");
                table.ForeignKey(
                    name: "FK_stock_movements_products_product_id",
                    column: x => x.product_id,
                    principalTable: "products",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_purchase_lines_purchase_line_id",
                    column: x => x.purchase_line_id,
                    principalTable: "purchase_lines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_stock_movements_sales_lines_sales_line_id",
                    column: x => x.sales_line_id,
                    principalTable: "sales_lines",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_categories_name",
            table: "categories",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_collections_collection_date",
            table: "collections",
            column: "collection_date");

        migrationBuilder.CreateIndex(
            name: "IX_collections_created_by",
            table: "collections",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_collections_customer_id_collection_date",
            table: "collections",
            columns: new[] { "customer_id", "collection_date" });

        migrationBuilder.CreateIndex(
            name: "IX_collections_receipt_number",
            table: "collections",
            column: "receipt_number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_collections_request_id",
            table: "collections",
            column: "request_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_customers_customer_code",
            table: "customers",
            column: "customer_code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_customers_shop_name",
            table: "customers",
            column: "shop_name");

        migrationBuilder.CreateIndex(
            name: "IX_products_category_id",
            table: "products",
            column: "category_id");

        migrationBuilder.CreateIndex(
            name: "IX_products_name",
            table: "products",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_products_product_code",
            table: "products",
            column: "product_code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_headers_created_by",
            table: "purchase_headers",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_purchase_headers_purchase_date",
            table: "purchase_headers",
            column: "purchase_date");

        migrationBuilder.CreateIndex(
            name: "IX_purchase_headers_purchase_number",
            table: "purchase_headers",
            column: "purchase_number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_headers_request_id",
            table: "purchase_headers",
            column: "request_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_purchase_headers_supplier_id_purchase_date",
            table: "purchase_headers",
            columns: new[] { "supplier_id", "purchase_date" });

        migrationBuilder.CreateIndex(
            name: "IX_purchase_lines_product_id",
            table: "purchase_lines",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_purchase_lines_purchase_id",
            table: "purchase_lines",
            column: "purchase_id");

        migrationBuilder.CreateIndex(
            name: "IX_sales_headers_created_by",
            table: "sales_headers",
            column: "created_by");

        migrationBuilder.CreateIndex(
            name: "IX_sales_headers_customer_id_sale_date",
            table: "sales_headers",
            columns: new[] { "customer_id", "sale_date" });

        migrationBuilder.CreateIndex(
            name: "IX_sales_headers_invoice_number",
            table: "sales_headers",
            column: "invoice_number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sales_headers_request_id",
            table: "sales_headers",
            column: "request_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_sales_headers_sale_date",
            table: "sales_headers",
            column: "sale_date");

        migrationBuilder.CreateIndex(
            name: "IX_sales_lines_product_id",
            table: "sales_lines",
            column: "product_id");

        migrationBuilder.CreateIndex(
            name: "IX_sales_lines_sale_id",
            table: "sales_lines",
            column: "sale_id");

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_product_id_movement_date",
            table: "stock_movements",
            columns: new[] { "product_id", "movement_date" });

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_purchase_line_id",
            table: "stock_movements",
            column: "purchase_line_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_stock_movements_sales_line_id",
            table: "stock_movements",
            column: "sales_line_id",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_suppliers_name",
            table: "suppliers",
            column: "name");

        migrationBuilder.CreateIndex(
            name: "IX_suppliers_supplier_code",
            table: "suppliers",
            column: "supplier_code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_username",
            table: "users",
            column: "username",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "collections");

        migrationBuilder.DropTable(
            name: "stock_movements");

        migrationBuilder.DropTable(
            name: "purchase_lines");

        migrationBuilder.DropTable(
            name: "sales_lines");

        migrationBuilder.DropTable(
            name: "purchase_headers");

        migrationBuilder.DropTable(
            name: "products");

        migrationBuilder.DropTable(
            name: "sales_headers");

        migrationBuilder.DropTable(
            name: "suppliers");

        migrationBuilder.DropTable(
            name: "categories");

        migrationBuilder.DropTable(
            name: "customers");

        migrationBuilder.DropTable(
            name: "users");
    }
}
