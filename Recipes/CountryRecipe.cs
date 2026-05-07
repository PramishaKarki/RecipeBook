using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Recipes
{
    public class CountryRecipe : Recipe
    {
        public string Region { get; set; }
        public string CulturalBackground { get; set; }

        public CountryRecipe():base()
        {
            Region = "";
            CulturalBackground = "";
        }
    }
}
