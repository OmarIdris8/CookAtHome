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

            var context = new LetsCookContext(options);
            context.Ingredients.AddRange(
                new Ingredient { Id = 1, Name = "Salt" },
                new Ingredient { Id = 2, Name = "Pepper" });
            context.SaveChanges();
            return context;
        }
        [Fact]
        public async Task IndexReturnIngredients()
        {
            var context = GetDbContext();

            var controller = new IngredientController(context);
            var result = await controller.Index();

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<List<Ingredient>>(viewResult.Model);
            Assert.Equal(2, model.Count);
        }
        /*[Fact]
        public async Task FilteredList()
        {
            var context = GetDbContext();
            var controller = new IngredientController(context);

            var result = await controller.Search("Pepper");

            var viewResult = Assert.IsType(result);
            var model = Assert.IsAssignableFrom<List<Ingredient>>(viewResult.Model);
            Assert.Single(model);
            Assert.Equal("Salt", model.First().Name); 
        } */
    }
}
