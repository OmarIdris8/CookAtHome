using LetsCook.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace LetsCook.Data
{
    public static class DbInitializer
    {
        public static void Seed(LetsCookContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if any recipes exist; if so, skip seeding
            if (context.Recipes.Any()) return;

            // all sample ingredients
            var ingredient = new Ingredient[]
            {
                new Ingredient { Name = "Salt" },
                new Ingredient { Name = "Pepper" },
                new Ingredient { Name = "Olive Oil" },
                new Ingredient { Name = "Ground Beef" },
                new Ingredient { Name = "Cheddar" },
                new Ingredient { Name = "Onion" },
                new Ingredient { Name = "Tomato" },
                new Ingredient { Name = "Lettuce" },
                new Ingredient { Name = "Bread" },
                new Ingredient { Name = "Peanutbutter" },                
                new Ingredient { Name = "Jelly" },
                new Ingredient { Name = "Cooked Chicken" },
                new Ingredient { Name = "Cooked Bacon" },
                new Ingredient { Name = "Feta" },


            };

            context.Ingredients.AddRange(ingredient);
            context.SaveChanges();

            // Sample recipes
            var recipes = new Recipe[]
            {
                new Recipe
                {
                    Name = "Cheese Burger",
                    Instructions = "1. Shape quarter pound of ground beef into flat burger and season with salt and pepper. 2. Heat olive oil in pan and cook burger until browned. 3. Flip on other side, cook for 4 minutes and add cheese to melt. 4. While burger rests, cut a couple slices of onion and tomato. 5. Assemble burger on bread, then add lettuce, tomato, onion, and condiments of your choice."
                },
                new Recipe
                {
                    Name = "PB&J",
                    Instructions = "1. Get two slices of bread. 2. Smear peanut butter on one slice and on the other smear jelly. 3. Place slices together!"
                },
                new Recipe
                {
                    Name = "Cobb Salad",
                    Instructions = "1. Add water and egg to pot and boil for 5 minutes 2. While egg is cooking, add chopped lettuce to bowl and top with cooked chicken, cooked bacon, feta cheese, and cut tomato. 3. Once egg is done, run under cold water, peel shell, and cut egg. 4. Add egg to salad and top with dressing of your choice. "
                }
            };

            context.Recipes.AddRange(recipes);
            context.SaveChanges();

            // Junction table entries for many-to-many relationship
            var ingredientRecipes = new IngredientRecipe[]
            {
                // Cheese Burger
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[0].Id }, // Salt
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[1].Id }, // Pepper
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[2].Id }, // Olive Oil
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[3].Id }, // Ground Beef
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[4].Id }, // Cheddar
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[5].Id }, // Onion
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[6].Id }, // Tomato
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[7].Id }, // Lettuce
                new IngredientRecipe { RecipeId = recipes[0].Id, IngredientId = ingredient[8].Id }, // Bread

                // PB&J
                new IngredientRecipe { RecipeId = recipes[1].Id, IngredientId = ingredient[8].Id }, // Bread
                new IngredientRecipe { RecipeId = recipes[1].Id, IngredientId = ingredient[9].Id }, // Peanutbutter
                new IngredientRecipe { RecipeId = recipes[1].Id, IngredientId = ingredient[10].Id }, // Jelly

                // Cobb Salad
                new IngredientRecipe { RecipeId = recipes[2].Id, IngredientId = ingredient[7].Id }, // Lettuce
                new IngredientRecipe { RecipeId = recipes[2].Id, IngredientId = ingredient[6].Id }, // Tomato
                new IngredientRecipe { RecipeId = recipes[2].Id, IngredientId = ingredient[11].Id }, // Cooked Chicken
                new IngredientRecipe { RecipeId = recipes[2].Id, IngredientId = ingredient[12].Id }, // Cooked Bacon
                new IngredientRecipe { RecipeId = recipes[2].Id, IngredientId = ingredient[13].Id }  // Feta
            };

            context.IngredientRecipes.AddRange(ingredientRecipes);
            context.SaveChanges();
        }
    }
}