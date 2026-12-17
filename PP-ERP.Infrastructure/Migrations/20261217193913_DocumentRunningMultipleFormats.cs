using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DocumentRunningMultipleFormats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_DOCUMENT_TYPE",
                table: "DOCUMENT_RUNNING_SETTING");

            migrationBuilder.DropIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD",
                table: "DOCUMENT_RUNNING");

            // เปิด/ปิดเลขอัตโนมัติย้ายไปอยู่ที่ IS_ACTIVE ของแต่ละรูปแบบ
            migrationBuilder.Sql("UPDATE DOCUMENT_RUNNING_SETTING SET IS_ACTIVE = IS_AUTO WHERE IS_DELETE = 0");

            migrationBuilder.DropColumn(
                name: "IS_AUTO",
                table: "DOCUMENT_RUNNING_SETTING");

            migrationBuilder.AddColumn<int>(
                name: "SORT_ORDER",
                table: "DOCUMENT_RUNNING_SETTING",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING",
                type: "int",
                nullable: true);

            // ตัวนับรหัส master data เดิม (ประเภทละ 1 รูปแบบ) ผูกกับรูปแบบนั้น เพื่อให้นับต่อจากเลขเดิม
            migrationBuilder.Sql(@"
                UPDATE r SET DOCUMENT_RUNNING_SETTING_ID = s.DOCUMENT_RUNNING_SETTING_ID
                FROM DOCUMENT_RUNNING r
                INNER JOIN DOCUMENT_RUNNING_SETTING s ON s.DOCUMENT_TYPE = r.DOCUMENT_TYPE AND s.IS_DELETE = 0
                WHERE r.COMPANY_ID IS NULL AND r.BRANCH_ID IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_DOCUMENT_TYPE",
                table: "DOCUMENT_RUNNING_SETTING",
                column: "DOCUMENT_TYPE",
                filter: "[IS_DELETE] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "DOCUMENT_TYPE", "PERIOD", "DOCUMENT_RUNNING_SETTING_ID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING",
                column: "DOCUMENT_RUNNING_SETTING_ID");

            migrationBuilder.AddForeignKey(
                name: "FK_DOCUMENT_RUNNING_DOCUMENT_RUNNING_SETTING_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING",
                column: "DOCUMENT_RUNNING_SETTING_ID",
                principalTable: "DOCUMENT_RUNNING_SETTING",
                principalColumn: "DOCUMENT_RUNNING_SETTING_ID",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DOCUMENT_RUNNING_DOCUMENT_RUNNING_SETTING_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING");

            migrationBuilder.DropIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_DOCUMENT_TYPE",
                table: "DOCUMENT_RUNNING_SETTING");

            migrationBuilder.DropIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING");

            migrationBuilder.DropIndex(
                name: "IX_DOCUMENT_RUNNING_DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING");

            // ย้อนกลับเป็นประเภทละ 1 รูปแบบ: เก็บรูปแบบแรกของแต่ละประเภท ที่เหลือ soft delete
            migrationBuilder.Sql(@"
                UPDATE s SET IS_DELETE = 1, IS_ACTIVE = 0
                FROM DOCUMENT_RUNNING_SETTING s
                WHERE s.IS_DELETE = 0 AND EXISTS (
                    SELECT 1 FROM DOCUMENT_RUNNING_SETTING f
                    WHERE f.DOCUMENT_TYPE = s.DOCUMENT_TYPE AND f.IS_DELETE = 0
                      AND (f.SORT_ORDER < s.SORT_ORDER OR (f.SORT_ORDER = s.SORT_ORDER AND f.DOCUMENT_RUNNING_SETTING_ID < s.DOCUMENT_RUNNING_SETTING_ID)))");
            migrationBuilder.Sql("DELETE FROM DOCUMENT_RUNNING WHERE COMPANY_ID IS NULL AND DOCUMENT_RUNNING_SETTING_ID NOT IN (SELECT DOCUMENT_RUNNING_SETTING_ID FROM DOCUMENT_RUNNING_SETTING WHERE IS_DELETE = 0)");

            migrationBuilder.DropColumn(
                name: "SORT_ORDER",
                table: "DOCUMENT_RUNNING_SETTING");

            migrationBuilder.DropColumn(
                name: "DOCUMENT_RUNNING_SETTING_ID",
                table: "DOCUMENT_RUNNING");

            migrationBuilder.AddColumn<bool>(
                name: "IS_AUTO",
                table: "DOCUMENT_RUNNING_SETTING",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE DOCUMENT_RUNNING_SETTING SET IS_AUTO = IS_ACTIVE");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_DOCUMENT_TYPE",
                table: "DOCUMENT_RUNNING_SETTING",
                column: "DOCUMENT_TYPE",
                unique: true,
                filter: "[IS_DELETE] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD",
                table: "DOCUMENT_RUNNING",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "DOCUMENT_TYPE", "PERIOD" },
                unique: true);
        }
    }
}
