using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_VENDOR_VENDOR_CODE",
                table: "VENDOR");

            migrationBuilder.AddColumn<string>(
                name: "ADDRESS",
                table: "VENDOR",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CONTACT_NAME",
                table: "VENDOR",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EMAIL",
                table: "VENDOR",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PAYMENT_TERM_ID",
                table: "VENDOR",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PHONE",
                table: "VENDOR",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TAX_BRANCH_NO",
                table: "VENDOR",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TAX_NO",
                table: "VENDOR",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PAYMENT_TERM",
                columns: table => new
                {
                    PAYMENT_TERM_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PAYMENT_TERM_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PAYMENT_TERM_NAME = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    CREDIT_DAYS = table.Column<int>(type: "int", nullable: false),
                    COMMENTS = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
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
                    table.PrimaryKey("PK_PAYMENT_TERM", x => x.PAYMENT_TERM_ID);
                });

            migrationBuilder.CreateTable(
                name: "UOM",
                columns: table => new
                {
                    UOM_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UOM_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UOM_NAME = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UOM_NAME_ENG = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    COMMENTS = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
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
                    table.PrimaryKey("PK_UOM", x => x.UOM_ID);
                });

            migrationBuilder.CreateTable(
                name: "CUSTOMER",
                columns: table => new
                {
                    CUSTOMER_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CUSTOMER_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CUSTOMER_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CUSTOMER_NAME_ENG = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CUSTOMER_FULLNAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CUSTOMER_FULLNAME_ENG = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    TITLE_ID = table.Column<int>(type: "int", nullable: true),
                    TAX_NO = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TAX_BRANCH_NO = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    CONTACT_NAME = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    PHONE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    EMAIL = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ADDRESS = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    PAYMENT_TERM_ID = table.Column<int>(type: "int", nullable: true),
                    CREDIT_LIMIT = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    COMMENTS = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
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
                    table.PrimaryKey("PK_CUSTOMER", x => x.CUSTOMER_ID);
                    table.ForeignKey(
                        name: "FK_CUSTOMER_FLEX_ITEM_TITLE_ID",
                        column: x => x.TITLE_ID,
                        principalTable: "FLEX_ITEM",
                        principalColumn: "FLEX_ITEM_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CUSTOMER_PAYMENT_TERM_PAYMENT_TERM_ID",
                        column: x => x.PAYMENT_TERM_ID,
                        principalTable: "PAYMENT_TERM",
                        principalColumn: "PAYMENT_TERM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT",
                columns: table => new
                {
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PRODUCT_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PRODUCT_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PRODUCT_NAME_ENG = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    BARCODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    UOM_ID = table.Column<int>(type: "int", nullable: false),
                    IS_STOCK_ITEM = table.Column<bool>(type: "bit", nullable: false),
                    PURCHASE_PRICE = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    SALE_PRICE = table.Column<decimal>(type: "decimal(18,4)", precision: 18, scale: 4, nullable: false),
                    COMMENTS = table.Column<string>(type: "nvarchar(4000)", maxLength: 4000, nullable: true),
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
                    table.PrimaryKey("PK_PRODUCT", x => x.PRODUCT_ID);
                    table.ForeignKey(
                        name: "FK_PRODUCT_UOM_UOM_ID",
                        column: x => x.UOM_ID,
                        principalTable: "UOM",
                        principalColumn: "UOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_VENDOR_PAYMENT_TERM_ID",
                table: "VENDOR",
                column: "PAYMENT_TERM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_VENDOR_VENDOR_CODE",
                table: "VENDOR",
                column: "VENDOR_CODE",
                unique: true,
                filter: "[IS_DELETE] = 0 AND [VENDOR_CODE] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMER_CUSTOMER_CODE",
                table: "CUSTOMER",
                column: "CUSTOMER_CODE",
                unique: true,
                filter: "[IS_DELETE] = 0 AND [CUSTOMER_CODE] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMER_PAYMENT_TERM_ID",
                table: "CUSTOMER",
                column: "PAYMENT_TERM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_CUSTOMER_TITLE_ID",
                table: "CUSTOMER",
                column: "TITLE_ID");

            migrationBuilder.CreateIndex(
                name: "IX_PAYMENT_TERM_PAYMENT_TERM_CODE",
                table: "PAYMENT_TERM",
                column: "PAYMENT_TERM_CODE",
                unique: true,
                filter: "[IS_DELETE] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_PRODUCT_CODE",
                table: "PRODUCT",
                column: "PRODUCT_CODE",
                unique: true,
                filter: "[IS_DELETE] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_PRODUCT_UOM_ID",
                table: "PRODUCT",
                column: "UOM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_UOM_UOM_CODE",
                table: "UOM",
                column: "UOM_CODE",
                unique: true,
                filter: "[IS_DELETE] = 0");

            migrationBuilder.AddForeignKey(
                name: "FK_VENDOR_PAYMENT_TERM_PAYMENT_TERM_ID",
                table: "VENDOR",
                column: "PAYMENT_TERM_ID",
                principalTable: "PAYMENT_TERM",
                principalColumn: "PAYMENT_TERM_ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VENDOR_PAYMENT_TERM_PAYMENT_TERM_ID",
                table: "VENDOR");

            migrationBuilder.DropTable(
                name: "CUSTOMER");

            migrationBuilder.DropTable(
                name: "PRODUCT");

            migrationBuilder.DropTable(
                name: "PAYMENT_TERM");

            migrationBuilder.DropTable(
                name: "UOM");

            migrationBuilder.DropIndex(
                name: "IX_VENDOR_PAYMENT_TERM_ID",
                table: "VENDOR");

            migrationBuilder.DropIndex(
                name: "IX_VENDOR_VENDOR_CODE",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "ADDRESS",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "CONTACT_NAME",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "EMAIL",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "PAYMENT_TERM_ID",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "PHONE",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "TAX_BRANCH_NO",
                table: "VENDOR");

            migrationBuilder.DropColumn(
                name: "TAX_NO",
                table: "VENDOR");

            migrationBuilder.CreateIndex(
                name: "IX_VENDOR_VENDOR_CODE",
                table: "VENDOR",
                column: "VENDOR_CODE");
        }
    }
}
