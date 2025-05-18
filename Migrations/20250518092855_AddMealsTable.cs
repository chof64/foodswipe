using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace foodswipe.Migrations
{
    /// <inheritdoc />
    public partial class AddMealsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Meals",
                columns: table => new
                {
                    idMeal = table.Column<string>(type: "TEXT", nullable: false),
                    strMeal = table.Column<string>(type: "TEXT", nullable: true),
                    strCategory = table.Column<string>(type: "TEXT", nullable: true),
                    strArea = table.Column<string>(type: "TEXT", nullable: true),
                    strInstructions = table.Column<string>(type: "TEXT", nullable: true),
                    strMealThumb = table.Column<string>(type: "TEXT", nullable: true),
                    strTags = table.Column<string>(type: "TEXT", nullable: true),
                    strYoutube = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient1 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient2 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient3 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient4 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient5 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient6 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient7 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient8 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient9 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient10 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient11 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient12 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient13 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient14 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient15 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient16 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient17 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient18 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient19 = table.Column<string>(type: "TEXT", nullable: true),
                    strIngredient20 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure1 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure2 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure3 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure4 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure5 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure6 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure7 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure8 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure9 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure10 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure11 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure12 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure13 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure14 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure15 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure16 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure17 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure18 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure19 = table.Column<string>(type: "TEXT", nullable: true),
                    strMeasure20 = table.Column<string>(type: "TEXT", nullable: true),
                    strSource = table.Column<string>(type: "TEXT", nullable: true),
                    strImageSource = table.Column<string>(type: "TEXT", nullable: true),
                    strCreativeCommonsConfirmed = table.Column<string>(type: "TEXT", nullable: true),
                    dateModified = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Meals", x => x.idMeal);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Meals");
        }
    }
}
