using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class addDashboardSettingsAccountRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "Account4",
                table: "DashboardSettings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Account3",
                table: "DashboardSettings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Account2",
                table: "DashboardSettings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Account1",
                table: "DashboardSettings",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            // Null out values that don't point to an existing account so the FKs can be created
            foreach (var column in new[] { "Account1", "Account2", "Account3", "Account4" })
                migrationBuilder.Sql($"UPDATE DashboardSettings SET [{column}] = NULL WHERE [{column}] IS NOT NULL AND [{column}] NOT IN (SELECT Id FROM Accounts)");

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSettings_Account1",
                table: "DashboardSettings",
                column: "Account1");

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSettings_Account2",
                table: "DashboardSettings",
                column: "Account2");

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSettings_Account3",
                table: "DashboardSettings",
                column: "Account3");

            migrationBuilder.CreateIndex(
                name: "IX_DashboardSettings_Account4",
                table: "DashboardSettings",
                column: "Account4");

            migrationBuilder.AddForeignKey(
                name: "FK_DashboardSettings_Accounts_Account1",
                table: "DashboardSettings",
                column: "Account1",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DashboardSettings_Accounts_Account2",
                table: "DashboardSettings",
                column: "Account2",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DashboardSettings_Accounts_Account3",
                table: "DashboardSettings",
                column: "Account3",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DashboardSettings_Accounts_Account4",
                table: "DashboardSettings",
                column: "Account4",
                principalTable: "Accounts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DashboardSettings_Accounts_Account1",
                table: "DashboardSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_DashboardSettings_Accounts_Account2",
                table: "DashboardSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_DashboardSettings_Accounts_Account3",
                table: "DashboardSettings");

            migrationBuilder.DropForeignKey(
                name: "FK_DashboardSettings_Accounts_Account4",
                table: "DashboardSettings");

            migrationBuilder.DropIndex(
                name: "IX_DashboardSettings_Account1",
                table: "DashboardSettings");

            migrationBuilder.DropIndex(
                name: "IX_DashboardSettings_Account2",
                table: "DashboardSettings");

            migrationBuilder.DropIndex(
                name: "IX_DashboardSettings_Account3",
                table: "DashboardSettings");

            migrationBuilder.DropIndex(
                name: "IX_DashboardSettings_Account4",
                table: "DashboardSettings");

            migrationBuilder.AlterColumn<int>(
                name: "Account4",
                table: "DashboardSettings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Account3",
                table: "DashboardSettings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Account2",
                table: "DashboardSettings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Account1",
                table: "DashboardSettings",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);
        }
    }
}
