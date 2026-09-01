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

    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.IngredientRecipes)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return NotFound();

        ViewBag.Ingredients = await _context.Ingredients.ToListAsync();

        return View(recipe);
    }

    [HttpPost]

    public async Task<IActionResult> Edit(
    int id,
    Recipe recipe,
    List<int> selectedIngredients,
    string NewIngredientName)
    {
        if (id != recipe.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Ingredients = await _context.Ingredients.ToListAsync();
            return View(recipe);
        }

        var recipeToUpdate = await _context.Recipes
            .Include(r => r.IngredientRecipes)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipeToUpdate == null)
            return NotFound();

        // Update basic fields
        recipeToUpdate.Name = recipe.Name;
        recipeToUpdate.Instructions = recipe.Instructions;

        // Clear existing ingredient links
        recipeToUpdate.IngredientRecipes.Clear();

        // Handle new ingredient (same logic as Create)
        if (!string.IsNullOrWhiteSpace(NewIngredientName))
        {
            var existingIngredient = await _context.Ingredients
                .FirstOrDefaultAsync(i => i.Name.ToLower() == NewIngredientName.ToLower());

            if (existingIngredient != null)
            {
                selectedIngredients.Add(existingIngredient.Id);
            }
            else
            {
                var newIngredient = new Ingredient
                {
                    Name = NewIngredientName.Trim()
                };

                _context.Ingredients.Add(newIngredient);
                await _context.SaveChangesAsync();

                selectedIngredients.Add(newIngredient.Id);
            }
        }

        // Re-add ingredient links
        recipeToUpdate.IngredientRecipes = selectedIngredients
            .Select(id => new IngredientRecipe
            {
                IngredientId = id
            })
            .ToList();

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    public async Task<IActionResult> Create(Recipe recipe, List<int> selectedIngredients, string NewIngredientName)
    {
        if (ModelState.IsValid)
        {
            if (!string.IsNullOrWhiteSpace(NewIngredientName))
            {
                var existingIngredient = await _context.Ingredients
                    .FirstOrDefaultAsync(i => i.Name.ToLower() == NewIngredientName.ToLower());

                if (existingIngredient != null)
                {
                    selectedIngredients.Add(existingIngredient.Id);
                }
                else
                {
                    var newIngredient = new Ingredient
                    {
                        Name = NewIngredientName.Trim()
                    };

                    _context.Ingredients.Add(newIngredient);
                    await _context.SaveChangesAsync();

                    selectedIngredients.Add(newIngredient.Id);
                }
            }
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
        var recipes = await _context.Recipes
            .OrderBy(r => r.Name)
            .ToListAsync();

        return View(recipes);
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
