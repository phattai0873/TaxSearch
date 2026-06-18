using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdminTaxSearch.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBusinessInfoSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RequestedByUserId",
                table: "BusinessInfo",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "UpdateDate",
                table: "BusinessInfo",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequestedByUserId",
                table: "BusinessInfo");

            migrationBuilder.DropColumn(
                name: "UpdateDate",
                table: "BusinessInfo");
        }
    }
}
