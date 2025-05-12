using System.Text;
using System.Threading.Tasks;
using LetsCook.Controllers;
using LetsCook.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using LetsCook.Data;

namespace LetsCook.Tests.ControllerTests
{
    public class IngredientControllerTests
    {
        private LetsCookContext GetDbContext()
        {
            var options = new DbContextOptionsBuilder<LetsCookContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .EnableSensitiveDataLogging()
                .Options;

            
            return new LetsCookContext(options);
        }
        [Fact]
        public async Task IndexReturnIngredients()
        {
            var context = GetDbContext();
            context.Ingredients.AddRange(
                new Ingredient { Name = "Sugar" },
                new Ingredient { Name = "Flour" });
            context.SaveChanges();

            var controller = new IngredientController(context);
            var result = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<Ingredient>>(viewResult.Model);
            Assert.Equal(2, model.Count);
        }
        [Fact]
        public async Task FilterRecipes_ReturnsMatches()
        {
            var context = GetDbContext();

            var ingredient1 = new Ingredient { Id = 1, Name = "Flour" };
            var ingredient2 = new Ingredient { Id = 2, Name = "Sugar" };

            var recipe = new Recipe
            {
                Name = "Cookie",
                Instructions = "Mix It.",
                IngredientRecipes = new List<IngredientRecipe>
                {
                    new IngredientRecipe { IngredientId = 1 },
                    new IngredientRecipe {IngredientId = 2 }
                }
            };

            context.Ingredients.AddRange(ingredient1, ingredient2);
            context.Recipes.Add(recipe);
            context.SaveChanges();

            var controller = new IngredientController(context);
            var selectedIngredients = new List<int> { 1, 2 };

            var result = await controller.FilterRecipes(selectedIngredients);

            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("FilteredResults", viewResult.ViewName);
            var model = Assert.IsAssignableFrom<List<Recipe>>(viewResult.Model);
            Assert.Single(model);
            Assert.Equal("Cookie", model.First().Name);
        }
        [Fact]
        public async Task SearchReturnsIngredients()
        {
            var context = GetDbContext();
            context.Ingredients.AddRange(
                new Ingredient { Name = "Sugar" },
                new Ingredient { Name = "Flour" });
            context.SaveChanges();

            var controller = new IngredientController(context);

            var result = await controller.Search();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<Ingredient>>(viewResult.Model);
            Assert.Equal(2, model.Count);
        }
    }
}
