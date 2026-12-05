using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shareme.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Coworkee0126 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "GroupId",
                schema: "cw",
                table: "ChatConversations",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChatConversations_TenantId_GroupId",
                schema: "cw",
                table: "ChatConversations",
                columns: new[] { "TenantId", "GroupId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ChatConversations_TenantId_GroupId",
                schema: "cw",
                table: "ChatConversations");

            migrationBuilder.DropColumn(
                name: "GroupId",
                schema: "cw",
                table: "ChatConversations");
        }
    }
}
