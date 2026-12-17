using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PP_ERP.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AuthUsernameUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SYS_USER_USERNAME",
                table: "SYS_USER",
                column: "USERNAME",
                unique: true,
                filter: "[IS_DELETE] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SYS_USER_USERNAME",
                table: "SYS_USER");
        }
    }
}
