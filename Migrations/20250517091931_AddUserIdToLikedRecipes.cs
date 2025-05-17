using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace foodswipe.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToLikedRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "LikedRecipes",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LikedRecipes");
        }
    }
}
