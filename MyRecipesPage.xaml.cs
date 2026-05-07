using System;
using System.Collections.Generic;
using System.Text;
using RecipeBook.Recipes;

namespace RecipeBook;

public partial class MyRecipesPage : ContentPage
{
    public MyRecipesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadUserRecipes();
    }

    private void LoadUserRecipes()
    {
        MyRecipeList.ItemsSource = null;
        MyRecipeList.ItemsSource = App.Manager.UserRecipes;
        EmptyLabel.IsVisible = App.Manager.UserRecipes.Count == 0;
        MyRecipeList.IsVisible = App.Manager.UserRecipes.Count > 0;
    }

    private async void OnUserRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        Recipe? selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;

        if (selectedRecipe == null)
        {
            return;
        }

        await Navigation.PushAsync(new RecipeDetailsPage(selectedRecipe));

        MyRecipeList.SelectedItem = null;
    }

    private async void DeleteRecipe_Clicked(object sender, EventArgs e)
    {
        Button? button = sender as Button;

        if (button == null)
            return;

        Recipe? recipe = button.CommandParameter as Recipe;

        if (recipe == null)
            return;

        bool confirm = await DisplayAlertAsync(
            "Delete Recipe",
            "Are you sure you want to delete " + recipe.Name + "?",
            "Yes",
            "No");

        if (confirm)
        {
            App.Manager.DeleteRecipe(recipe);

            await DisplayAlertAsync("Deleted", recipe.Name + " was deleted.", "OK");

            LoadUserRecipes();
        }
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
