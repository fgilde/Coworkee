using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Coworkee0126 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FilterMode",
                schema: "cw",
                table: "WebhookSubscriptions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "NewStateMatches",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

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

            migrationBuilder.AlterColumn<string>(
                name: "FilterMode",
                schema: "cw",
                table: "WebhookSubscriptions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldDefaultValue: "NewStateMatches");
        }
    }
}
