using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shareme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataFilterLinks",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EntitySet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Property = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    TargetSet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataFilterLinks", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DataFilters",
                schema: "cw",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    EntitySet = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Layer = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LayerKey = table.Column<Guid>(type: "uuid", nullable: true),
                    Query = table.Column<string>(type: "text", nullable: false),
                    AppliesToDetails = table.Column<bool>(type: "boolean", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    ModifiedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataFilters", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataFilterLinks_EntitySet",
                schema: "cw",
                table: "DataFilterLinks",
                column: "EntitySet",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DataFilters_TenantId_EntitySet_Layer_LayerKey",
                schema: "cw",
                table: "DataFilters",
                columns: new[] { "TenantId", "EntitySet", "Layer", "LayerKey" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DataFilterLinks",
                schema: "cw");

            migrationBuilder.DropTable(
                name: "DataFilters",
                schema: "cw");
        }
    }
}
