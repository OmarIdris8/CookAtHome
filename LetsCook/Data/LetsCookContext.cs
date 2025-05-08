using Microsoft.EntityFrameworkCore;
using LetsCook.Models;
namespace LetsCook.Data
{
    public class LetsCookContext : DbContext
    {
        public LetsCookContext(DbContextOptions<LetsCookContext> options) : base(options) { }

        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<IngredientRecipe> IngredientRecipes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IngredientRecipe>()
                .HasKey(ir => new { ir.RecipeId, ir.IngredientId });
        }

    }   
}