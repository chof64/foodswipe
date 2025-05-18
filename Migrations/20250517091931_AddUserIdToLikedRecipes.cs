using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace foodswipe.Migrations
{
    public partial class AddUserIdToLikedRecipes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserId",
                table: "LikedRecipes",
                type: "TEXT",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "LikedRecipes");
        }
    }
}
