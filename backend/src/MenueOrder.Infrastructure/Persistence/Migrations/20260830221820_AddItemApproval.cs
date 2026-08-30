using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MenueOrder.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddItemApproval : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "StationId",
                table: "OrderItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "StationId",
                table: "MenuItems",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_StationId",
                table: "OrderItems",
                column: "StationId");

            migrationBuilder.CreateIndex(
                name: "IX_MenuItems_StationId",
                table: "MenuItems",
                column: "StationId");

            migrationBuilder.AddForeignKey(
                name: "FK_MenuItems_Stations_StationId",
                table: "MenuItems",
                column: "StationId",
                principalTable: "Stations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Stations_StationId",
                table: "OrderItems",
                column: "StationId",
                principalTable: "Stations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MenuItems_Stations_StationId",
                table: "MenuItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Stations_StationId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_OrderItems_StationId",
                table: "OrderItems");

            migrationBuilder.DropIndex(
                name: "IX_MenuItems_StationId",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "StationId",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "StationId",
                table: "MenuItems");
        }
    }
}
