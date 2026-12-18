using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryFifo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "STOCK_ADJUSTMENT",
                columns: table => new
                {
                    STOCK_ADJUSTMENT_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COMPANY_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
                    STOCK_ADJUSTMENT_NO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    STOCK_ADJUSTMENT_DATE = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_STOCK_ADJUSTMENT", x => x.STOCK_ADJUSTMENT_ID);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_COMPANY_COMPANY_ID",
                        column: x => x.COMPANY_ID,
                        principalTable: "COMPANY",
                        principalColumn: "COMPANY_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_FLEX_ITEM_DOCUMENT_STATUS_ID",
                        column: x => x.DOCUMENT_STATUS_ID,
                        principalTable: "FLEX_ITEM",
                        principalColumn: "FLEX_ITEM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "STOCK_TRANSACTION",
                columns: table => new
                {
                    STOCK_TRANSACTION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COMPANY_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false),
                    TRANSACTION_DATE = table.Column<DateTime>(type: "date", nullable: false),
                    DOCUMENT_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DOCUMENT_ID = table.Column<int>(type: "int", nullable: false),
                    DOCUMENT_LINE_ID = table.Column<int>(type: "int", nullable: true),
                    DOCUMENT_NO = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    QTY_IN = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    QTY_OUT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    QTY_REMAINING = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_COST = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    COST_AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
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
                    table.PrimaryKey("PK_STOCK_TRANSACTION", x => x.STOCK_TRANSACTION_ID);
                    table.ForeignKey(
                        name: "FK_STOCK_TRANSACTION_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_TRANSACTION_COMPANY_COMPANY_ID",
                        column: x => x.COMPANY_ID,
                        principalTable: "COMPANY",
                        principalColumn: "COMPANY_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_TRANSACTION_PRODUCT_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCT",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "STOCK_ADJUSTMENT_LINE",
                columns: table => new
                {
                    STOCK_ADJUSTMENT_LINE_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    STOCK_ADJUSTMENT_ID = table.Column<int>(type: "int", nullable: false),
                    LINE_NO = table.Column<int>(type: "int", nullable: false),
                    ADJUST_TYPE = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    PRODUCT_ID = table.Column<int>(type: "int", nullable: false),
                    PRODUCT_CODE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    PRODUCT_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    UOM_ID = table.Column<int>(type: "int", nullable: false),
                    UOM_NAME = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_COST = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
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
                    table.PrimaryKey("PK_STOCK_ADJUSTMENT_LINE", x => x.STOCK_ADJUSTMENT_LINE_ID);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_LINE_PRODUCT_PRODUCT_ID",
                        column: x => x.PRODUCT_ID,
                        principalTable: "PRODUCT",
                        principalColumn: "PRODUCT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_LINE_STOCK_ADJUSTMENT_STOCK_ADJUSTMENT_ID",
                        column: x => x.STOCK_ADJUSTMENT_ID,
                        principalTable: "STOCK_ADJUSTMENT",
                        principalColumn: "STOCK_ADJUSTMENT_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_ADJUSTMENT_LINE_UOM_UOM_ID",
                        column: x => x.UOM_ID,
                        principalTable: "UOM",
                        principalColumn: "UOM_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "STOCK_COST_ALLOCATION",
                columns: table => new
                {
                    STOCK_COST_ALLOCATION_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OUT_TRANSACTION_ID = table.Column<int>(type: "int", nullable: false),
                    IN_TRANSACTION_ID = table.Column<int>(type: "int", nullable: false),
                    QTY = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    UNIT_COST = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    COST_AMOUNT = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CREATED_DATE = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_STOCK_COST_ALLOCATION", x => x.STOCK_COST_ALLOCATION_ID);
                    table.ForeignKey(
                        name: "FK_STOCK_COST_ALLOCATION_STOCK_TRANSACTION_IN_TRANSACTION_ID",
                        column: x => x.IN_TRANSACTION_ID,
                        principalTable: "STOCK_TRANSACTION",
                        principalColumn: "STOCK_TRANSACTION_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_STOCK_COST_ALLOCATION_STOCK_TRANSACTION_OUT_TRANSACTION_ID",
                        column: x => x.OUT_TRANSACTION_ID,
                        principalTable: "STOCK_TRANSACTION",
                        principalColumn: "STOCK_TRANSACTION_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_BRANCH_ID",
                table: "STOCK_ADJUSTMENT",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_COMPANY_ID_BRANCH_ID_STOCK_ADJUSTMENT_NO",
                table: "STOCK_ADJUSTMENT",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "STOCK_ADJUSTMENT_NO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_DOCUMENT_STATUS_ID",
                table: "STOCK_ADJUSTMENT",
                column: "DOCUMENT_STATUS_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_LINE_PRODUCT_ID",
                table: "STOCK_ADJUSTMENT_LINE",
                column: "PRODUCT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_LINE_STOCK_ADJUSTMENT_ID",
                table: "STOCK_ADJUSTMENT_LINE",
                column: "STOCK_ADJUSTMENT_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_ADJUSTMENT_LINE_UOM_ID",
                table: "STOCK_ADJUSTMENT_LINE",
                column: "UOM_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_COST_ALLOCATION_IN_TRANSACTION_ID",
                table: "STOCK_COST_ALLOCATION",
                column: "IN_TRANSACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_COST_ALLOCATION_OUT_TRANSACTION_ID",
                table: "STOCK_COST_ALLOCATION",
                column: "OUT_TRANSACTION_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_TRANSACTION_BRANCH_ID",
                table: "STOCK_TRANSACTION",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_TRANSACTION_COMPANY_ID_BRANCH_ID_PRODUCT_ID_TRANSACTION_DATE_STOCK_TRANSACTION_ID",
                table: "STOCK_TRANSACTION",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "PRODUCT_ID", "TRANSACTION_DATE", "STOCK_TRANSACTION_ID" });

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_TRANSACTION_DOCUMENT_TYPE_DOCUMENT_ID",
                table: "STOCK_TRANSACTION",
                columns: new[] { "DOCUMENT_TYPE", "DOCUMENT_ID" });

            migrationBuilder.CreateIndex(
                name: "IX_STOCK_TRANSACTION_PRODUCT_ID",
                table: "STOCK_TRANSACTION",
                column: "PRODUCT_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "STOCK_ADJUSTMENT_LINE");

            migrationBuilder.DropTable(
                name: "STOCK_COST_ALLOCATION");

            migrationBuilder.DropTable(
                name: "STOCK_ADJUSTMENT");

            migrationBuilder.DropTable(
                name: "STOCK_TRANSACTION");
        }
    }
}
