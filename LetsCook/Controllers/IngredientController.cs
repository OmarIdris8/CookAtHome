using LetsCook.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LetsCook.Controllers
{
    public class IngredientController : Controller
    {
        private readonly LetsCookContext _context;

        public IngredientController(LetsCookContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ingredients = await _context.Ingredients.ToListAsync();
            return View(ingredients);
        }

        public async Task<IActionResult> Search()
        {
            var ingredients = await _context.Ingredients.ToListAsync();
            return View(ingredients);
        }

        [HttpPost]
        public async Task<IActionResult> FilterRecipes(List<int> selectedIngredients)
        {
            var recipes = await _context.Recipes
            .Include(r => r.IngredientRecipes)
            .ThenInclude(ir => ir.Ingredient)
            .ToListAsync();

            var filteredRecipes = recipes
            .Where(r => selectedIngredients.All(id =>
            r.IngredientRecipes.Any(ir => ir.IngredientId == id)))
            .ToList();

            return View("FilteredResults", filteredRecipes);
        }
    }
}