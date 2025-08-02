using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthenticationService.DataBase.Migrations
{
    /// <inheritdoc />
    public partial class changedLoginInAccountToEmailAndMarkedAsUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Login",
                table: "Accounts",
                newName: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Accounts_Email",
                table: "Accounts",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Accounts_Email",
                table: "Accounts");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Accounts",
                newName: "Login");
        }
    }
}
