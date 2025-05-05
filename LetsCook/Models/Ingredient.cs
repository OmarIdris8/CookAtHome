using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LetsCook.Models
{
    public class Ingredient
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public List<IngredientRecipe> IngredientRecipes { get; set; } = new();
    }
}

