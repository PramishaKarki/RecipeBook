using System;
using System.Collections.Generic;
using System.Text;
using RecipeBook.Recipes;

namespace RecipeBook.Interfaces
{
    public interface ISearchable
    {
        List<Recipe> SearchRecipes(string keyword);
    }
}
