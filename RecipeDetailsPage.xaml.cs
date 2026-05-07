using System;
using System.Collections.Generic;
using System.Text;
using RecipeBook.Recipes;

namespace RecipeBook;

public partial class RecipeDetailsPage : ContentPage
{
    private Recipe currentRecipe;
    public RecipeDetailsPage(Recipe recipe)
    {
        InitializeComponent();
        currentRecipe = recipe;
        BindingContext = new
        {
            recipe.Name,
            CountryRegionText = $"Country/Region : {recipe.Country}",
            recipe.Description,
            recipe.ImagePath,
            IngredientsText = string.Join("\n", recipe.Ingredients),
            StepsText = string.Join("\n", recipe.Steps)
        };
    }

    private async void OnAddToFavoritesClicked(object sender, EventArgs e)
    {
        bool added = App.Manager.AddToFavorites(currentRecipe);
        if (added)
        {
            await DisplayAlertAsync("Favorites", $"{currentRecipe.Name} has been added to your favorites.", "OK");
        }
        else
        {
            await DisplayAlertAsync("Favorites", $"{currentRecipe.Name} is already in your favorites.", "OK");
        }
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
