using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Recipes
{
    public class Recipe
    {
        public string Name { get; set; }
        public string Country { get; set; }
        public string Description { get; set; }

        public List<string> Ingredients { get; set; }
        public List<string> Steps { get; set; }

        public string ImagePath { get; set; }

        public Recipe()
        {
            Ingredients = new List<string>();
            Steps = new List<string>();
        }
    }
}
