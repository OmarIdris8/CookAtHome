using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using System;
using LetsCook.Data;
using LetsCook.Models;

public class RecipeController : Controller
{
    private readonly LetsCookContext _context;

    public RecipeController(LetsCookContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var ingredients = await _context.Ingredients.ToListAsync();
        ViewBag.Ingredients = ingredients;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(Recipe recipe, List<int> selectedIngredients)
    {
        if (ModelState.IsValid)
        {
            recipe.IngredientRecipes = selectedIngredients.Select(id => new IngredientRecipe
            {
                IngredientId = id
            }).ToList();

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
        return View(recipe);
    }
    public async Task<IActionResult> Index()
    {
        var recipe = await _context.Recipes.ToListAsync();
        return View(recipe);
    }

    public async Task<IActionResult> Details(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.IngredientRecipes)
                .ThenInclude(ir => ir.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return NotFound();

        return View(recipe);
    }
}
