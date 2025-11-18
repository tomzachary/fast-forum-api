using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FastForumApi.Migrations
{
    /// <inheritdoc />
    public partial class AddUserHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserHash",
                table: "users",
                type: "character varying(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_users_UserHash",
                table: "users",
                column: "UserHash",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_users_UserHash",
                table: "users");

            migrationBuilder.DropColumn(
                name: "UserHash",
                table: "users");
        }
    }
}
