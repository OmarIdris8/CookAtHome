
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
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

    // GET: Recipe/Index
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var recipes = await _context.Recipes
            .OrderBy(r => r.Name)
            .ToListAsync();

        return View(recipes);
    }

    // GET: Recipe/Details
    [HttpGet]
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

    // GET: Recipe/Create
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Ingredients = await _context.Ingredients
            .OrderBy(i => i.Name)
            .ToListAsync();

        return View();
    }

    // POST: Recipe/Create
    [HttpPost]
    public async Task<IActionResult> Create(
        Recipe recipe,
        List<int> selectedIngredients,
        List<string> NewIngredientNames)
    {
        selectedIngredients ??= new List<int>();
        NewIngredientNames ??= new List<string>();

        if (ModelState.IsValid)
        {
            foreach (var ingredientName in NewIngredientNames)
            {
                if (string.IsNullOrWhiteSpace(ingredientName))
                    continue;

                var trimmedName = ingredientName.Trim();

                var existingIngredient = await _context.Ingredients
                    .FirstOrDefaultAsync(i =>
                        i.Name.ToLower() == trimmedName.ToLower());

                if (existingIngredient != null)
                {
                    selectedIngredients.Add(existingIngredient.Id);
                }
                else
                {
                    var newIngredient = new Ingredient
                    {
                        Name = trimmedName
                    };

                    _context.Ingredients.Add(newIngredient);
                    await _context.SaveChangesAsync();

                    selectedIngredients.Add(newIngredient.Id);
                }
            }

            recipe.IngredientRecipes = selectedIngredients
                .Distinct()
                .Select(id => new IngredientRecipe
                {
                    IngredientId = id
                })
                .ToList();

            _context.Recipes.Add(recipe);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.Ingredients = await _context.Ingredients
            .OrderBy(i => i.Name)
            .ToListAsync();

        return View(recipe);
    }

    // GET: Recipe/Edit
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _context.Recipes
            .Include(r => r.IngredientRecipes)
                .ThenInclude(ir => ir.Ingredient)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipe == null)
            return NotFound();

        ViewBag.Ingredients = await _context.Ingredients
            .OrderBy(i => i.Name)
            .ToListAsync();

        return View(recipe);
    }

    // POST: Recipe/Edit
    [HttpPost]
    public async Task<IActionResult> Edit(
        int id,
        Recipe recipe,
        List<int> selectedIngredients,
        List<string> NewIngredientNames)
    {
        selectedIngredients ??= new List<int>();
        NewIngredientNames ??= new List<string>();

        if (id != recipe.Id)
            return NotFound();

        if (!ModelState.IsValid)
        {
            ViewBag.Ingredients = await _context.Ingredients
                .OrderBy(i => i.Name)
                .ToListAsync();

            return View(recipe);
        }

        var recipeToUpdate = await _context.Recipes
            .Include(r => r.IngredientRecipes)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (recipeToUpdate == null)
            return NotFound();

        // Update basic recipe fields
        recipeToUpdate.Name = recipe.Name;
        recipeToUpdate.Instructions = recipe.Instructions;

        // Remove existing ingredient links
        recipeToUpdate.IngredientRecipes.Clear();

        // Process newly entered ingredients
        foreach (var ingredientName in NewIngredientNames)
        {
            if (string.IsNullOrWhiteSpace(ingredientName))
                continue;

            var trimmedName = ingredientName.Trim();

            var existingIngredient = await _context.Ingredients
                .FirstOrDefaultAsync(i =>
                    i.Name.ToLower() == trimmedName.ToLower());

            if (existingIngredient != null)
            {
                selectedIngredients.Add(existingIngredient.Id);
            }
            else
            {
                var newIngredient = new Ingredient
                {
                    Name = trimmedName
                };

                _context.Ingredients.Add(newIngredient);
                await _context.SaveChangesAsync();

                selectedIngredients.Add(newIngredient.Id);
            }
        }

        // Rebuild ingredient relationships
        recipeToUpdate.IngredientRecipes = selectedIngredients
            .Distinct()
            .Select(id => new IngredientRecipe
            {
                IngredientId = id
            })
            .ToList();

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}
