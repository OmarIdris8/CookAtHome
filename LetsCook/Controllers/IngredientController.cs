using LetsCook.Data;
using LetsCook.Models;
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
            var ingredients = await _context.Ingredients
                .OrderBy(i => i.Name)
                .ToListAsync();

            return View(ingredients);
        }

        public async Task<IActionResult> Search()
        {
            var ingredients = await _context.Ingredients
                .OrderBy(i => i.Name)
                .ToListAsync();

            return View(ingredients);
        }
        public IActionResult Ingredients()
        {
            var ingredients = _context.Ingredients
                .OrderBy(i => i.Name)
                .ToList();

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

        public async Task<IActionResult> ByIngredient(int id)
        {
            var recipes = await _context.Recipes
                .Include(r => r.IngredientRecipes)
                .ThenInclude (ir => ir.Ingredient)
                .Where(r => r.IngredientRecipes.Any(ir => ir.IngredientId == id))
                .ToListAsync();

            return View("FilteredResults", recipes);
        }

        
    }
}