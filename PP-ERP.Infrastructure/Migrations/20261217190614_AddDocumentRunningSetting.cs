using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentRunningSetting : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SQL Server ไม่ยอมเปลี่ยน NULL ของคอลัมน์ที่มี index / FK อ้างอยู่: ถอดออกก่อนแล้วสร้างใหม่
            migrationBuilder.DropForeignKey(name: "FK_DOCUMENT_RUNNING_BRANCH_BRANCH_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropForeignKey(name: "FK_DOCUMENT_RUNNING_COMPANY_COMPANY_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropIndex(name: "IX_DOCUMENT_RUNNING_BRANCH_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropIndex(name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD", table: "DOCUMENT_RUNNING");

            migrationBuilder.AlterColumn<int>(
                name: "COMPANY_ID",
                table: "DOCUMENT_RUNNING",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                column: "BRANCH_ID");

            // ไม่มี filter: unique index ของ SQL Server นับ NULL เป็นค่าเดียวกัน ตัวนับ GLOBAL จึงไม่ซ้ำด้วย
            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD",
                table: "DOCUMENT_RUNNING",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "DOCUMENT_TYPE", "PERIOD" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DOCUMENT_RUNNING_BRANCH_BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                column: "BRANCH_ID",
                principalTable: "BRANCH",
                principalColumn: "BRANCH_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DOCUMENT_RUNNING_COMPANY_COMPANY_ID",
                table: "DOCUMENT_RUNNING",
                column: "COMPANY_ID",
                principalTable: "COMPANY",
                principalColumn: "COMPANY_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.CreateTable(
                name: "DOCUMENT_RUNNING_SETTING",
                columns: table => new
                {
                    DOCUMENT_RUNNING_SETTING_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOCUMENT_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IS_AUTO = table.Column<bool>(type: "bit", nullable: false),
                    PREFIX = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FORMAT = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    RUNNING_LENGTH = table.Column<int>(type: "int", nullable: false),
                    RESET_TYPE = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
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
                    table.PrimaryKey("PK_DOCUMENT_RUNNING_SETTING", x => x.DOCUMENT_RUNNING_SETTING_ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_DOCUMENT_TYPE",
                table: "DOCUMENT_RUNNING_SETTING",
                column: "DOCUMENT_TYPE",
                unique: true,
                filter: "[IS_DELETE] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DOCUMENT_RUNNING_SETTING");

            // ตัวนับ GLOBAL (master data) ไม่มีบริษัท/สาขา ต้องลบก่อนกลับเป็น NOT NULL
            migrationBuilder.Sql("DELETE FROM DOCUMENT_RUNNING WHERE COMPANY_ID IS NULL OR BRANCH_ID IS NULL");

            migrationBuilder.DropForeignKey(name: "FK_DOCUMENT_RUNNING_BRANCH_BRANCH_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropForeignKey(name: "FK_DOCUMENT_RUNNING_COMPANY_COMPANY_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropIndex(name: "IX_DOCUMENT_RUNNING_BRANCH_ID", table: "DOCUMENT_RUNNING");
            migrationBuilder.DropIndex(name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD", table: "DOCUMENT_RUNNING");

            migrationBuilder.AlterColumn<int>(
                name: "COMPANY_ID",
                table: "DOCUMENT_RUNNING",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                column: "BRANCH_ID");

            // ไม่มี filter: unique index ของ SQL Server นับ NULL เป็นค่าเดียวกัน ตัวนับ GLOBAL จึงไม่ซ้ำด้วย
            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_COMPANY_ID_BRANCH_ID_DOCUMENT_TYPE_PERIOD",
                table: "DOCUMENT_RUNNING",
                columns: new[] { "COMPANY_ID", "BRANCH_ID", "DOCUMENT_TYPE", "PERIOD" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DOCUMENT_RUNNING_BRANCH_BRANCH_ID",
                table: "DOCUMENT_RUNNING",
                column: "BRANCH_ID",
                principalTable: "BRANCH",
                principalColumn: "BRANCH_ID",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DOCUMENT_RUNNING_COMPANY_COMPANY_ID",
                table: "DOCUMENT_RUNNING",
                column: "COMPANY_ID",
                principalTable: "COMPANY",
                principalColumn: "COMPANY_ID",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
