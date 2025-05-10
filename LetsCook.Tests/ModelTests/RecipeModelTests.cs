using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LetsCook.Models;

namespace LetsCook.Tests.ModelTests
{
    public class RecipeModelTests
    {
        private List<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void RecipeMissingName()
        {
            var recipe = new Recipe
            {
                Instructions = "Preheat oven to 350."
            };
            var validationResults = ValidateModel(recipe);

            Assert.Contains(validationResults, v => v.MemberNames.Contains("Name"));
        }
        [Fact]
        public void RecipeMissingInstructions()
        {
            var recipe = new Recipe
            {
                Name = "Avacado Toast"
            };
            var validationResults = ValidateModel(recipe);
            Assert.Contains(validationResults, v => v.MemberNames.Contains("Instructions"));
        }
        [Fact]
        public void RecipeWithNameAndInstructions()
        {
            var recipe = new Recipe
            {
                Name = "Fried Chicken",
                Instructions = "Fry the chicken."
            };
            var validationResults = ValidateModel(recipe);
            Assert.Empty(validationResults);
        }
    }
}
