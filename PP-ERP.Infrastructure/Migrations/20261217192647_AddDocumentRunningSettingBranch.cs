using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDocumentRunningSettingBranch : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ALL_BRANCHES",
                table: "DOCUMENT_RUNNING_SETTING",
                type: "bit",
                nullable: false,
                defaultValue: true); // แถวเดิมทั้งหมดเคยใช้กับทุกสาขา

            migrationBuilder.CreateTable(
                name: "DOCUMENT_RUNNING_SETTING_BRANCH",
                columns: table => new
                {
                    DOCUMENT_RUNNING_SETTING_BRANCH_ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DOCUMENT_RUNNING_SETTING_ID = table.Column<int>(type: "int", nullable: false),
                    BRANCH_ID = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_DOCUMENT_RUNNING_SETTING_BRANCH", x => x.DOCUMENT_RUNNING_SETTING_BRANCH_ID);
                    table.ForeignKey(
                        name: "FK_DOCUMENT_RUNNING_SETTING_BRANCH_BRANCH_BRANCH_ID",
                        column: x => x.BRANCH_ID,
                        principalTable: "BRANCH",
                        principalColumn: "BRANCH_ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DOCUMENT_RUNNING_SETTING_BRANCH_DOCUMENT_RUNNING_SETTING_DOCUMENT_RUNNING_SETTING_ID",
                        column: x => x.DOCUMENT_RUNNING_SETTING_ID,
                        principalTable: "DOCUMENT_RUNNING_SETTING",
                        principalColumn: "DOCUMENT_RUNNING_SETTING_ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_BRANCH_BRANCH_ID",
                table: "DOCUMENT_RUNNING_SETTING_BRANCH",
                column: "BRANCH_ID");

            migrationBuilder.CreateIndex(
                name: "IX_DOCUMENT_RUNNING_SETTING_BRANCH_DOCUMENT_RUNNING_SETTING_ID_BRANCH_ID",
                table: "DOCUMENT_RUNNING_SETTING_BRANCH",
                columns: new[] { "DOCUMENT_RUNNING_SETTING_ID", "BRANCH_ID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DOCUMENT_RUNNING_SETTING_BRANCH");

            migrationBuilder.DropColumn(
                name: "ALL_BRANCHES",
                table: "DOCUMENT_RUNNING_SETTING");
        }
    }
}
