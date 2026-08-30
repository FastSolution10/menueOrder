using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MenueOrder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBranchRateLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "MaxOrdersPerCustomerSessionPerWindow",
                table: "Branches",
                type: "int",
                nullable: false,
                defaultValue: 10);

            migrationBuilder.AddColumn<int>(
                name: "RateLimitWindowMinutes",
                table: "Branches",
                type: "int",
                nullable: false,
                defaultValue: 15);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaxOrdersPerCustomerSessionPerWindow",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "RateLimitWindowMinutes",
                table: "Branches");
        }
    }
}
