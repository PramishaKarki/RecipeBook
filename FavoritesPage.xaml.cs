using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using RecipeBook.Recipes;

namespace RecipeBook;

public partial class FavoritesPage : ContentPage
{
    public FavoritesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadFavorites();
    }

    private void LoadFavorites()
    {
        FavoritesList.ItemsSource = null;
        FavoritesList.ItemsSource = App.Manager.FavoriteRecipes;

        EmptyLabel.IsVisible = App.Manager.FavoriteRecipes.Count == 0;
        FavoritesList.IsVisible = App.Manager.FavoriteRecipes.Count > 0;
    }

    private async void RemoveFavorite_Clicked(object sender, EventArgs e)
    {
        Button? button = sender as Button;

        if (button == null)
            return;

        Recipe? recipe = button.CommandParameter as Recipe;

        if (recipe == null)
            return;

        App.Manager.RemoveFromFavorites(recipe);

        await DisplayAlertAsync("Removed", recipe.Name + " was removed from favorites.", "OK");

        LoadFavorites();
    }

    private async void OnFavoriteSelected(object sender, SelectionChangedEventArgs e)
    {
        Recipe? selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selectedRecipe == null)
        {
            return;
        }
        await Navigation.PushAsync(new RecipeDetailsPage(selectedRecipe));
        FavoritesList.SelectedItem = null;
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}


