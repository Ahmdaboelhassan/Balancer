using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Migrations
{
    /// <inheritdoc />
    public partial class addSettingsRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Null out values that don't point to an existing account / cost center so the FKs can be created
            foreach (var column in new[]
            {
                "DefaultCreditAccount", "DefaultDebitAccount", "ExpensesAccount", "RevenueAccount",
                "AssetsAccount", "CurrentAssetsAccount", "FixedAssetsAccount", "CurrentCashAccount",
                "LiabilitiesAccount", "InvestmentAccount", "BanksAccount", "DrawersAccount",
            })
                migrationBuilder.Sql($"UPDATE Settings SET [{column}] = NULL WHERE [{column}] IS NOT NULL AND [{column}] NOT IN (SELECT Id FROM Accounts)");

            foreach (var column in new[] { "NotBudgetCostCenter", "MonthPlanCostCenter" })
                migrationBuilder.Sql($"UPDATE Settings SET [{column}] = NULL WHERE [{column}] IS NOT NULL AND [{column}] NOT IN (SELECT Id FROM CostCenters)");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_AssetsAccount",
                table: "Settings",
                column: "AssetsAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_BanksAccount",
                table: "Settings",
                column: "BanksAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_CurrentAssetsAccount",
                table: "Settings",
                column: "CurrentAssetsAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_CurrentCashAccount",
                table: "Settings",
                column: "CurrentCashAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_DefaultCreditAccount",
                table: "Settings",
                column: "DefaultCreditAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_DefaultDebitAccount",
                table: "Settings",
                column: "DefaultDebitAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_DrawersAccount",
                table: "Settings",
                column: "DrawersAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_ExpensesAccount",
                table: "Settings",
                column: "ExpensesAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_FixedAssetsAccount",
                table: "Settings",
                column: "FixedAssetsAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_InvestmentAccount",
                table: "Settings",
                column: "InvestmentAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_LiabilitiesAccount",
                table: "Settings",
                column: "LiabilitiesAccount");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_MonthPlanCostCenter",
                table: "Settings",
                column: "MonthPlanCostCenter");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_NotBudgetCostCenter",
                table: "Settings",
                column: "NotBudgetCostCenter");

            migrationBuilder.CreateIndex(
                name: "IX_Settings_RevenueAccount",
                table: "Settings",
                column: "RevenueAccount");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_AssetsAccount",
                table: "Settings",
                column: "AssetsAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_BanksAccount",
                table: "Settings",
                column: "BanksAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_CurrentAssetsAccount",
                table: "Settings",
                column: "CurrentAssetsAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_CurrentCashAccount",
                table: "Settings",
                column: "CurrentCashAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_DefaultCreditAccount",
                table: "Settings",
                column: "DefaultCreditAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_DefaultDebitAccount",
                table: "Settings",
                column: "DefaultDebitAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_DrawersAccount",
                table: "Settings",
                column: "DrawersAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_ExpensesAccount",
                table: "Settings",
                column: "ExpensesAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_FixedAssetsAccount",
                table: "Settings",
                column: "FixedAssetsAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_InvestmentAccount",
                table: "Settings",
                column: "InvestmentAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_LiabilitiesAccount",
                table: "Settings",
                column: "LiabilitiesAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Accounts_RevenueAccount",
                table: "Settings",
                column: "RevenueAccount",
                principalTable: "Accounts",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_CostCenters_MonthPlanCostCenter",
                table: "Settings",
                column: "MonthPlanCostCenter",
                principalTable: "CostCenters",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_CostCenters_NotBudgetCostCenter",
                table: "Settings",
                column: "NotBudgetCostCenter",
                principalTable: "CostCenters",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_AssetsAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_BanksAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_CurrentAssetsAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_CurrentCashAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_DefaultCreditAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_DefaultDebitAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_DrawersAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_ExpensesAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_FixedAssetsAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_InvestmentAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_LiabilitiesAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Accounts_RevenueAccount",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_CostCenters_MonthPlanCostCenter",
                table: "Settings");

            migrationBuilder.DropForeignKey(
                name: "FK_Settings_CostCenters_NotBudgetCostCenter",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_AssetsAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_BanksAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_CurrentAssetsAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_CurrentCashAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_DefaultCreditAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_DefaultDebitAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_DrawersAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_ExpensesAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_FixedAssetsAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_InvestmentAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_LiabilitiesAccount",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_MonthPlanCostCenter",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_NotBudgetCostCenter",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_RevenueAccount",
                table: "Settings");
        }
    }
}
