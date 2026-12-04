using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WebhookFilters : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FilterMode",
                schema: "cw",
                table: "WebhookSubscriptions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Filters",
                schema: "cw",
                table: "WebhookSubscriptions",
                type: "text",
                nullable: false,
                defaultValueSql: "'{}'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FilterMode",
                schema: "cw",
                table: "WebhookSubscriptions");

            migrationBuilder.DropColumn(
                name: "Filters",
                schema: "cw",
                table: "WebhookSubscriptions");
        }
    }
}
