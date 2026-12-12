using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shareme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ArrayDefaults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<Guid>>(
                name: "RoleIds",
                schema: "cw",
                table: "RateLimits",
                type: "uuid[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]");

            migrationBuilder.AlterColumn<List<Guid>>(
                name: "GroupIds",
                schema: "cw",
                table: "RateLimits",
                type: "uuid[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Recipients",
                schema: "cw",
                table: "ExportSchedules",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AlterColumn<List<Guid>>(
                name: "Groups",
                schema: "cw",
                table: "ExportSchedules",
                type: "uuid[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Scopes",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Origins",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<string>),
                oldType: "text[]");

            migrationBuilder.AlterColumn<List<string>>(
                name: "AllowedIpRanges",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                defaultValueSql: "'{}'",
                oldClrType: typeof(List<string>),
                oldType: "text[]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<List<Guid>>(
                name: "RoleIds",
                schema: "cw",
                table: "RateLimits",
                type: "uuid[]",
                nullable: false,
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<Guid>>(
                name: "GroupIds",
                schema: "cw",
                table: "RateLimits",
                type: "uuid[]",
                nullable: false,
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Recipients",
                schema: "cw",
                table: "ExportSchedules",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<Guid>>(
                name: "Groups",
                schema: "cw",
                table: "ExportSchedules",
                type: "uuid[]",
                nullable: false,
                oldClrType: typeof(List<Guid>),
                oldType: "uuid[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Scopes",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<string>>(
                name: "Origins",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");

            migrationBuilder.AlterColumn<List<string>>(
                name: "AllowedIpRanges",
                schema: "cw",
                table: "ApiKeys",
                type: "text[]",
                nullable: false,
                oldClrType: typeof(List<string>),
                oldType: "text[]",
                oldDefaultValueSql: "'{}'");
        }
    }
}
