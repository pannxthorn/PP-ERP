using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseDocuments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "APPROVED_BY_ID",
                table: "PURCHASE_ORDER",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "APPROVED_DATE",
                table: "PURCHASE_ORDER",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CREDIT_DAYS",
                table: "PURCHASE_ORDER",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "DELIVERY_DATE",
                table: "PURCHASE_ORDER",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IS_CLOSED_MANUALLY",
                table: "PURCHASE_ORDER",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PURCHASE_REQUEST_NO",
                table: "PURCHASE_ORDER",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "REFERENCE_NO",
                table: "PURCHASE_ORDER",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VAT_TYPE",
                table: "PURCHASE_ORDER",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "EXCLUDE");

            migrationBuilder.CreateTable(
                name: "GOODS_RECEIPT",
                columns: table => new
                {
                    GOODS_RECEIPT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COMPANY_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
                    GOODS_RECEIPT_NO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GOODS_RECEIPT_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VENDOR_ID = table.Column<int>(type: "int", nullable: false),
                    VENDOR_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VENDOR_FULLNAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PURCHASE_ORDER_ID = table.Column<int>(type: "int", nullable: true),
                    PURCHASE_ORDER_NO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    VENDOR_INVOICE_NO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VENDOR_INVOICE_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VAT_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "EXCLUDE"),
                    VAT_RATE = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    SUB_TOTAL = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DISCOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PRICE_AFTER_DISCOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PRICE_BEFORE_VAT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    VAT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    PRICE_AFTER_VAT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    GRAND_TOTAL = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DOCUMENT_STATUS_ID = table.Column<int>(type: "int", nullable: true),
                    DOCUMENT_STATUS_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DOCUMENT_STATUS_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DOCUMENT_STATUS_REASON = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    APPROVED_BY_ID = table.Column<int>(type: "int", nullable: true),
                    APPROVED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_BY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_UPDATE_ID = table.Column<int>(type: "int", nullable: false),
                    LAST_UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ROW_UN = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GOODS_RECEIPT", x => x.GOODS_RECEIPT_ID);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_COMPANY_COMPANY_ID",
                        column: x => x.COMPANY_ID,
                        principalTable: "COMPANY",
                        principalColumn: "COMPANY_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_FLEX_ITEM_DOCUMENT_STATUS_ID",
                        column: x => x.DOCUMENT_STATUS_ID,
                        principalTable: "FLEX_ITEM",
                        principalColumn: "FLEX_ITEM_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_PURCHASE_ORDER_PURCHASE_ORDER_ID",
                        column: x => x.PURCHASE_ORDER_ID,
                        principalTable: "PURCHASE_ORDER",
                        principalColumn: "PURCHASE_ORDER_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_VENDOR_VENDOR_ID",
                        column: x => x.VENDOR_ID,
                        principalTable: "VENDOR",
                        principalColumn: "VENDOR_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PURCHASE_REQUEST",
                columns: table => new
                {
                    PURCHASE_REQUEST_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COMPANY_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
                    PURCHASE_REQUEST_NO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PURCHASE_REQUEST_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    REQUIRED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    REQUESTER_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DEPARTMENT = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TOTAL_AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    DOCUMENT_STATUS_ID = table.Column<int>(type: "int", nullable: true),
                    DOCUMENT_STATUS_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DOCUMENT_STATUS_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    DOCUMENT_STATUS_REASON = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
                    IS_CLOSED_MANUALLY = table.Column<bool>(type: "bit", nullable: false),
                    APPROVED_BY_ID = table.Column<int>(type: "int", nullable: true),
                    APPROVED_DATE = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_BY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_UPDATE_ID = table.Column<int>(type: "int", nullable: false),
                    LAST_UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ROW_UN = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PURCHASE_REQUEST", x => x.PURCHASE_REQUEST_ID);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_COMPANY_COMPANY_ID",
                        column: x => x.COMPANY_ID,
                        principalTable: "COMPANY",
                        principalColumn: "COMPANY_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_FLEX_ITEM_DOCUMENT_STATUS_ID",
                        column: x => x.DOCUMENT_STATUS_ID,
                        principalTable: "FLEX_ITEM",
                        principalColumn: "FLEX_ITEM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PURCHASE_REQUEST_LINE",
                columns: table => new
                {
                    PURCHASE_REQUEST_LINE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PURCHASE_REQUEST_ID = table.Column<int>(type: "int", nullable: false),
                    LINE_NO = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PRODUCT_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UOM_ID = table.Column<int>(type: "int", nullable: false),
                    UOM_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_PRICE = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    ORDERED_QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_BY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_UPDATE_ID = table.Column<int>(type: "int", nullable: false),
                    LAST_UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ROW_UN = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PURCHASE_REQUEST_LINE", x => x.PURCHASE_REQUEST_LINE_ID);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_LINE_PRODUCT_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCT",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_LINE_PURCHASE_REQUEST_PURCHASE_REQUEST_ID",
                        column: x => x.PURCHASE_REQUEST_ID,
                        principalTable: "PURCHASE_REQUEST",
                        principalColumn: "PURCHASE_REQUEST_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_REQUEST_LINE_UOM_UOM_ID",
                        column: x => x.UOM_ID,
                        principalTable: "UOM",
                        principalColumn: "UOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PURCHASE_ORDER_LINE",
                columns: table => new
                {
                    PURCHASE_ORDER_LINE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PURCHASE_ORDER_ID = table.Column<int>(type: "int", nullable: false),
                    LINE_NO = table.Column<int>(type: "int", nullable: false),
                    PURCHASE_REQUEST_LINE_ID = table.Column<int>(type: "int", nullable: true),
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PRODUCT_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UOM_ID = table.Column<int>(type: "int", nullable: false),
                    UOM_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_PRICE = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DISCOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    RECEIVED_QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_BY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_UPDATE_ID = table.Column<int>(type: "int", nullable: false),
                    LAST_UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ROW_UN = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PURCHASE_ORDER_LINE", x => x.PURCHASE_ORDER_LINE_ID);
                    table.ForeignKey(
                        name: "FK_PURCHASE_ORDER_LINE_PRODUCT_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCT",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_ORDER_LINE_PURCHASE_ORDER_PURCHASE_ORDER_ID",
                        column: x => x.PURCHASE_ORDER_ID,
                        principalTable: "PURCHASE_ORDER",
                        principalColumn: "PURCHASE_ORDER_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_ORDER_LINE_PURCHASE_REQUEST_LINE_PURCHASE_REQUEST_LINE_ID",
                        column: x => x.PURCHASE_REQUEST_LINE_ID,
                        principalTable: "PURCHASE_REQUEST_LINE",
                        principalColumn: "PURCHASE_REQUEST_LINE_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PURCHASE_ORDER_LINE_UOM_UOM_ID",
                        column: x => x.UOM_ID,
                        principalTable: "UOM",
                        principalColumn: "UOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GOODS_RECEIPT_LINE",
                columns: table => new
                {
                    GOODS_RECEIPT_LINE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GOODS_RECEIPT_ID = table.Column<int>(type: "int", nullable: false),
                    LINE_NO = table.Column<int>(type: "int", nullable: false),
                    PURCHASE_ORDER_LINE_ID = table.Column<int>(type: "int", nullable: true),
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PRODUCT_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UOM_ID = table.Column<int>(type: "int", nullable: false),
                    UOM_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_PRICE = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    DISCOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    REMARK = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "bit", nullable: false),
                    IS_DELETE = table.Column<bool>(type: "bit", nullable: false),
                    CREATED_BY_ID = table.Column<int>(type: "int", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LAST_UPDATE_ID = table.Column<int>(type: "int", nullable: false),
                    LAST_UPDATE_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ROW_UN = table.Column<Guid>(type: "uniqueidentifier", nullable: false, defaultValueSql: "NEWID()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GOODS_RECEIPT_LINE", x => x.GOODS_RECEIPT_LINE_ID);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_LINE_GOODS_RECEIPT_GOODS_RECEIPT_ID",
                        column: x => x.GOODS_RECEIPT_ID,
                        principalTable: "GOODS_RECEIPT",
                        principalColumn: "GOODS_RECEIPT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_LINE_PRODUCT_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCT",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_LINE_PURCHASE_ORDER_LINE_PURCHASE_ORDER_LINE_ID",
                        column: x => x.PURCHASE_ORDER_LINE_ID,
                        principalTable: "PURCHASE_ORDER_LINE",
                        principalColumn: "PURCHASE_ORDER_LINE_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GOODS_RECEIPT_LINE_UOM_UOM_ID",
                        column: x => x.UOM_ID,
                        principalTable: "UOM",
                        principalColumn: "UOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER",
                column: "PAYMENT_TERM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER",
                column: "PURCHASE_REQUEST_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_BRANCH_ID",
                table: "GOODS_RECEIPT",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_COMPANY_ID_BRANCH_ID_GOODS_RECEIPT_NO",
                table: "GOODS_RECEIPT",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "GOODS_RECEIPT_NO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_DOCUMENT_STATUS_ID",
                table: "GOODS_RECEIPT",
                column: "DOCUMENT_STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_PURCHASE_ORDER_ID",
                table: "GOODS_RECEIPT",
                column: "PURCHASE_ORDER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_VENDOR_ID",
                table: "GOODS_RECEIPT",
                column: "VENDOR_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_LINE_GOODS_RECEIPT_ID",
                table: "GOODS_RECEIPT_LINE",
                column: "GOODS_RECEIPT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_LINE_PRODUCT_ID",
                table: "GOODS_RECEIPT_LINE",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_LINE_PURCHASE_ORDER_LINE_ID",
                table: "GOODS_RECEIPT_LINE",
                column: "PURCHASE_ORDER_LINE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_GOODS_RECEIPT_LINE_UOM_ID",
                table: "GOODS_RECEIPT_LINE",
                column: "UOM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_LINE_PRODUCT_ID",
                table: "PURCHASE_ORDER_LINE",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_LINE_PURCHASE_ORDER_ID",
                table: "PURCHASE_ORDER_LINE",
                column: "PURCHASE_ORDER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_LINE_PURCHASE_REQUEST_LINE_ID",
                table: "PURCHASE_ORDER_LINE",
                column: "PURCHASE_REQUEST_LINE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_LINE_UOM_ID",
                table: "PURCHASE_ORDER_LINE",
                column: "UOM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_BRANCH_ID",
                table: "PURCHASE_REQUEST",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_COMPANY_ID_BRANCH_ID_PURCHASE_REQUEST_NO",
                table: "PURCHASE_REQUEST",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "PURCHASE_REQUEST_NO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_DOCUMENT_STATUS_ID",
                table: "PURCHASE_REQUEST",
                column: "DOCUMENT_STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_LINE_PRODUCT_ID",
                table: "PURCHASE_REQUEST_LINE",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_LINE_PURCHASE_REQUEST_ID",
                table: "PURCHASE_REQUEST_LINE",
                column: "PURCHASE_REQUEST_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_REQUEST_LINE_UOM_ID",
                table: "PURCHASE_REQUEST_LINE",
                column: "UOM_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_PURCHASE_ORDER_PAYMENT_TERM_PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER",
                column: "PAYMENT_TERM_ID",
                principalTable: "PAYMENT_TERM",
                principalColumn: "PAYMENT_TERM_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PURCHASE_ORDER_PURCHASE_REQUEST_PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER",
                column: "PURCHASE_REQUEST_ID",
                principalTable: "PURCHASE_REQUEST",
                principalColumn: "PURCHASE_REQUEST_ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PURCHASE_ORDER_PAYMENT_TERM_PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropForeignKey(
                name: "FK_PURCHASE_ORDER_PURCHASE_REQUEST_PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropTable(
                name: "GOODS_RECEIPT_LINE");

            migrationBuilder.DropTable(
                name: "GOODS_RECEIPT");

            migrationBuilder.DropTable(
                name: "PURCHASE_ORDER_LINE");

            migrationBuilder.DropTable(
                name: "PURCHASE_REQUEST_LINE");

            migrationBuilder.DropTable(
                name: "PURCHASE_REQUEST");

            migrationBuilder.DropIndex(
                name: "IX_PURCHASE_ORDER_PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropIndex(
                name: "IX_PURCHASE_ORDER_PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "APPROVED_BY_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "APPROVED_DATE",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "CREDIT_DAYS",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "DELIVERY_DATE",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "IS_CLOSED_MANUALLY",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "PAYMENT_TERM_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "PURCHASE_REQUEST_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "PURCHASE_REQUEST_NO",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "REFERENCE_NO",
                table: "PURCHASE_ORDER");

            migrationBuilder.DropColumn(
                name: "VAT_TYPE",
                table: "PURCHASE_ORDER");
        }
    }
}
