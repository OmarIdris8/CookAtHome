using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LetsCook.Models
{
    public class Recipe
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="Recipe name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage ="Recipe instructions are required")]
        public string Instructions { get; set; }

        public List<IngredientRecipe> IngredientRecipes { get; set; } = new();
    }
}