using Microsoft.AspNetCore.Mvc;
using LetsCook.Controllers;
using LetsCook.Models;
using LetsCook.Data;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace LetsCook.Tests.ControllerTests
{
    public class RecipeControllerTests
    {
        private LetsCookContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<LetsCookContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .EnableSensitiveDataLogging()
                .Options;

            var context = new LetsCookContext(options);

            return context;
        }
        [Fact]
        public async Task IndexReturnView()
        {
            var context = GetDbContext();
            context.Recipes.Add(new Recipe
            {
                Id = 1,
                Name = "Test",
                Instructions = "Example"
            });
            context.SaveChanges();

            var controller = new RecipeController(context);
            var result = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<Recipe>>(viewResult.Model);
            Assert.Single(model);
        }
        [Fact]
        public async Task DetailsReturnView()
        {
            var context = GetDbContext();
            var recipe = new Recipe
            {
                Id = 1,
                Name = "Test",
                Instructions = "Example",
                IngredientRecipes = new List<IngredientRecipe>
                {
                    new IngredientRecipe { IngredientId = 1}
                }
            };
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var controller = new RecipeController(context);
            var result = await controller.Details(1);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<Recipe>(viewResult.Model);
            Assert.Equal("Test", recipe.Name);

        }

        [Fact]
        public async Task CreatePostValid()
        {
            var context = GetDbContext();
            var controller = new RecipeController(context);
            var recipe = new Recipe { Name = "Test", Instructions = "Example" };
            var selectedIngredients = new List<int> { 1 };

            var result = await controller.Create(
                recipe, new List<int>(), new List<string> { "Garlic" });
            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Index", redirect.ActionName);
        }

        [Fact]
        public async Task CreatePostInvalid()
        {
            var context = GetDbContext();
            var controller = new RecipeController(context);
            controller.ModelState.AddModelError("Name", "Required");

            var recipe = new Recipe();
            var result = await controller.Create(recipe, new List<int>(), new List<string>());
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<Recipe>(viewResult.Model);
        }
        [Fact]
        public async Task CreateReturnsWithIngredients()
        {
            var context = GetDbContext();
            context.Ingredients.AddRange(
                new Ingredient { Name = "Salt" },
                new Ingredient { Name = "Pepper" });
            context.SaveChanges();

            var controller = new RecipeController(context);

            var result = await controller.Create();

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.True(controller.ViewBag.Ingredients is List<Ingredient>);
            var ingredients = controller.ViewBag.Ingredients as List<Ingredient>;
            Assert.Equal(2, ingredients.Count);
        }
    }
}
