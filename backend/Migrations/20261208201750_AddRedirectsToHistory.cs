using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace api_inspector.Migrations
{
    /// <inheritdoc />
    public partial class AddRedirectsToHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Redirects",
                table: "request_history",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Redirects",
                table: "request_history");
        }
    }
}
