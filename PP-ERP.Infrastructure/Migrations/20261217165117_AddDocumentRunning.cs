using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentRunning : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PURCHASE_ORDER_COMPANY_ID",
                table: "PURCHASE_ORDER");

            migrationBuilder.CreateTable(
                name: "DOCUMENT_RUNNING",
                columns: table => new
                {
                    DOCUMENT_RUNNING_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COMPANY_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
                    DOCUMENT_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PERIOD = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    RESET_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PREFIX = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FORMAT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RUNNING_LENGTH = table.Column<int>(type: "int", nullable: false),
                    LAST_RUNNING_NO = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_DOCUMENT_RUNNING", x => x.DOCUMENT_RUNNING_ID);
                    table.ForeignKey(
                        name: "FK_DOCUMENT_RUNNING_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DOCUMENT_RUNNING_COMPANY_COMPANY_ID",
                        column: x => x.COMPANY_ID,
                        principalTable: "COMPANY",
                        principalColumn: "COMPANY_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_COMPANY_ID_BRANCH_ID_PURCHASE_ORDER_NO",
                table: "PURCHASE_ORDER",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "PURCHASE_ORDER_NO" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD",
                table: "DOCUMENT_RUNNING",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "DOCUMENT_TYPE", "PERIOD" },
                unique: true);

            // Seed FLEX: สถานะเอกสาร (idempotent, ไม่ fix ID เพื่อไม่ชนกับข้อมูล FLEX ที่มีอยู่แล้ว)
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM FLEX WHERE FLEX_CODE = N'DOCUMENT_STATUS')
    INSERT INTO FLEX (FLEX_CODE, FLEX_NAME, IS_ACTIVE, IS_DELETE, CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
    VALUES (N'DOCUMENT_STATUS', N'Document Status', 1, 0, 1, GETDATE(), 1, GETDATE());

DECLARE @FLEX_ID INT = (SELECT TOP 1 FLEX_ID FROM FLEX WHERE FLEX_CODE = N'DOCUMENT_STATUS' ORDER BY FLEX_ID);

INSERT INTO FLEX_ITEM (FLEX_ID, FLEX_ITEM_CODE, FLEX_ITEM_NAME, IS_ACTIVE, IS_DELETE, CREATED_BY_ID, CREATED_DATE, LAST_UPDATE_ID, LAST_UPDATE_DATE)
SELECT @FLEX_ID, s.CODE, s.NAME, 1, 0, 1, GETDATE(), 1, GETDATE()
FROM (VALUES (N'DRAFT', N'Draft', 1), (N'APPROVED', N'Approved', 2), (N'CLOSED', N'Closed', 3), (N'CANCELLED', N'Cancelled', 4)) AS s(CODE, NAME, SEQ)
WHERE NOT EXISTS (SELECT 1 FROM FLEX_ITEM fi WHERE fi.FLEX_ID = @FLEX_ID AND fi.FLEX_ITEM_CODE = s.CODE)
ORDER BY s.SEQ;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
DECLARE @FLEX_ID INT = (SELECT TOP 1 FLEX_ID FROM FLEX WHERE FLEX_CODE = N'DOCUMENT_STATUS' ORDER BY FLEX_ID);
IF @FLEX_ID IS NOT NULL AND NOT EXISTS (
    SELECT 1 FROM PURCHASE_ORDER po
    JOIN FLEX_ITEM fi ON fi.FLEX_ITEM_ID = po.DOCUMENT_STATUS_ID
    WHERE fi.FLEX_ID = @FLEX_ID)
BEGIN
    DELETE FROM FLEX_ITEM WHERE FLEX_ID = @FLEX_ID AND FLEX_ITEM_CODE IN (N'DRAFT', N'APPROVED', N'CLOSED', N'CANCELLED');
    IF NOT EXISTS (SELECT 1 FROM FLEX_ITEM WHERE FLEX_ID = @FLEX_ID)
        DELETE FROM FLEX WHERE FLEX_ID = @FLEX_ID;
END
");

            migrationBuilder.DropTable(
                name: "DOCUMENT_RUNNING");

            migrationBuilder.DropIndex(
                name: "IX_PURCHASE_ORDER_COMPANY_ID_BRANCH_ID_PURCHASE_ORDER_NO",
                table: "PURCHASE_ORDER");

            migrationBuilder.CreateIndex(
                name: "IX_PURCHASE_ORDER_COMPANY_ID",
                table: "PURCHASE_ORDER",
                column: "COMPANY_ID");
        }
    }
}
