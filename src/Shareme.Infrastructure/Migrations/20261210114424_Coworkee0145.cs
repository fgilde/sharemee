using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shareme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Coworkee0145 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<List<string>>(
                name: "AllowedIpRanges",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            migrationBuilder.AddColumn<int>(
                name: "Kind",
                schema: "cw",
                table: "ApiKeys",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<List<string>>(
                name: "Origins",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'");

            migrationBuilder.AddColumn<string>(
                name: "PublishableSecret",
                schema: "cw",
                table: "ApiKeys",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AllowedIpRanges",
                schema: "cw",
                table: "ApiKeys");

            migrationBuilder.DropColumn(
                name: "Kind",
                schema: "cw",
                table: "ApiKeys");

            migrationBuilder.DropColumn(
                name: "Origins",
                schema: "cw",
                table: "ApiKeys");

            migrationBuilder.DropColumn(
                name: "PublishableSecret",
                schema: "cw",
                table: "ApiKeys");
        }
    }
}
