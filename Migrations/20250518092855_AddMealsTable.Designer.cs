using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using foodswipe.Data;

#nullable disable

namespace foodswipe.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20250518092855_AddMealsTable")]
    partial class AddMealsTable
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "9.0.5");

            modelBuilder.Entity("foodswipe.Models.LikedRecipe", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<DateTime>("LikedAt")
                        .HasColumnType("TEXT");

                    b.Property<string>("RecipeId")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("UserId")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("LikedRecipes");
                });

            modelBuilder.Entity("foodswipe.Models.Meal", b =>
                {
                    b.Property<string>("idMeal")
                        .HasColumnType("TEXT");

                    b.Property<string>("dateModified")
                        .HasColumnType("TEXT");

                    b.Property<string>("strArea")
                        .HasColumnType("TEXT");

                    b.Property<string>("strCategory")
                        .HasColumnType("TEXT");

                    b.Property<string>("strCreativeCommonsConfirmed")
                        .HasColumnType("TEXT");

                    b.Property<string>("strImageSource")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient1")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient10")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient11")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient12")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient13")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient14")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient15")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient16")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient17")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient18")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient19")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient2")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient20")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient3")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient4")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient5")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient6")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient7")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient8")
                        .HasColumnType("TEXT");

                    b.Property<string>("strIngredient9")
                        .HasColumnType("TEXT");

                    b.Property<string>("strInstructions")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeal")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMealThumb")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure1")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure10")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure11")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure12")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure13")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure14")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure15")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure16")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure17")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure18")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure19")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure2")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure20")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure3")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure4")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure5")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure6")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure7")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure8")
                        .HasColumnType("TEXT");

                    b.Property<string>("strMeasure9")
                        .HasColumnType("TEXT");

                    b.Property<string>("strSource")
                        .HasColumnType("TEXT");

                    b.Property<string>("strTags")
                        .HasColumnType("TEXT");

                    b.Property<string>("strYoutube")
                        .HasColumnType("TEXT");

                    b.HasKey("idMeal");

                    b.ToTable("Meals");
                });

            modelBuilder.Entity("foodswipe.Models.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("INTEGER");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasColumnType("TEXT");

                    b.HasKey("Id");

                    b.ToTable("Users");
                });
#pragma warning restore 612, 618
        }
    }
}
