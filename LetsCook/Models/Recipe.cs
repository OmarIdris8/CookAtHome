using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LetsCook.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Instructions { get; set; }

        public List<IngredientRecipe> IngredientRecipes { get; set; } = new();
    }
}