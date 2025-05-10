using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using LetsCook.Models;

namespace LetsCook.Tests.ModelTests
{
    public class IngredientModelTests
    {
        private List<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, true);
            return results;
        }

        [Fact]
        public void IngredientMissingName()
        {
            var ingredient = new Ingredient
            {
                Name = null
            };
            var validationResults = ValidateModel(ingredient);
            Assert.Contains(validationResults, v => v.MemberNames.Contains("Name"));
        }
        [Fact]
        public void IngredientWithName()
        {
            var ingredient = new Ingredient
            {
                Name = "Salt"
            };
            var validationResults = ValidateModel(ingredient);
            Assert.Empty(validationResults);
        }
    }
}
