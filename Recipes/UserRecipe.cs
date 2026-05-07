using System;
using System.Collections.Generic;
using System.Text;

namespace RecipeBook.Recipes
{
    public class UserRecipe : Recipe
    {
        public DateTime DateAdded { get; set; }
        public string PersonalNotes { get; set; }
        public UserRecipe() : base() 
        {
            DateAdded = DateTime.Now;
            PersonalNotes = "";
        }
    }
}
