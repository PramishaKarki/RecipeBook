using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using RecipeBook.Recipes;
namespace RecipeBook;

public partial class OnlineRecipesPage : ContentPage
{
    private List<Recipe> onlineRecipes = new List<Recipe>();

    public OnlineRecipesPage()
    {
        InitializeComponent();
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void SearchOnline_Clicked(object sender, EventArgs e)
    {
        string query = OnlineSearchBar.Text;

        if (string.IsNullOrWhiteSpace(query))
        {
            await DisplayAlertAsync("Invalid Input", "Please enter a recipe name to search.", "OK");
            return;
        }

        try
        {
            StatusLabel.Text = "Searching...";

            string url = "https://www.themealdb.com/api/json/v1/1/search.php?s=" + Uri.EscapeDataString(query);

            using HttpClient client = new HttpClient();

            MealDbResponse? response = await client.GetFromJsonAsync<MealDbResponse>(url);

            onlineRecipes.Clear();

            if (response == null || response.Meals == null || response.Meals.Count == 0)
            {
                OnlineRecipeList.ItemsSource = null;
                StatusLabel.Text = "No online recipes found.";
                return;
            }

            foreach (MealDbMeal meal in response.Meals)
            {
                Recipe recipe = ConvertMealToRecipe(meal);
                onlineRecipes.Add(recipe);
            }

            OnlineRecipeList.ItemsSource = null;
            OnlineRecipeList.ItemsSource = onlineRecipes;

            StatusLabel.Text = onlineRecipes.Count + " recipe(s) found.";
        }
        catch (Exception)
        {
            StatusLabel.Text = "Online search failed.";
            await DisplayAlertAsync("Error", "Could not search online recipes. Check your internet connection.", "OK");
        }
    }

    private Recipe ConvertMealToRecipe(MealDbMeal meal)
    {
        List<string> ingredients = GetIngredients(meal);

        List<string> steps = new List<string>();

        if (!string.IsNullOrWhiteSpace(meal.Instructions))
        {
            steps = meal.Instructions
                .Split(new[] { "\r\n", "\n", "." }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .Take(10)
                .ToList();
        }

        if (steps.Count == 0)
        {
            steps.Add("No instructions available.");
        }

        return new CountryRecipe
        {
            Name = meal.Name ?? "Unknown Recipe",
            Country = meal.Area ?? "Unknown",
            Description = "Online recipe from TheMealDB" +
                          (string.IsNullOrWhiteSpace(meal.Category) ? "" : " - " + meal.Category),
            Ingredients = ingredients,
            Steps = steps,
            ImagePath = meal.ImageUrl ?? "",
            Region = meal.Area ?? "Unknown",
            CulturalBackground = "Recipe found using an online recipe API"
        };
    }

    private List<string> GetIngredients(MealDbMeal meal)
    {
        List<string> ingredients = new List<string>();

        AddIngredient(ingredients, meal.Ingredient1, meal.Measure1);
        AddIngredient(ingredients, meal.Ingredient2, meal.Measure2);
        AddIngredient(ingredients, meal.Ingredient3, meal.Measure3);
        AddIngredient(ingredients, meal.Ingredient4, meal.Measure4);
        AddIngredient(ingredients, meal.Ingredient5, meal.Measure5);
        AddIngredient(ingredients, meal.Ingredient6, meal.Measure6);
        AddIngredient(ingredients, meal.Ingredient7, meal.Measure7);
        AddIngredient(ingredients, meal.Ingredient8, meal.Measure8);
        AddIngredient(ingredients, meal.Ingredient9, meal.Measure9);
        AddIngredient(ingredients, meal.Ingredient10, meal.Measure10);
        AddIngredient(ingredients, meal.Ingredient11, meal.Measure11);
        AddIngredient(ingredients, meal.Ingredient12, meal.Measure12);
        AddIngredient(ingredients, meal.Ingredient13, meal.Measure13);
        AddIngredient(ingredients, meal.Ingredient14, meal.Measure14);
        AddIngredient(ingredients, meal.Ingredient15, meal.Measure15);
        AddIngredient(ingredients, meal.Ingredient16, meal.Measure16);
        AddIngredient(ingredients, meal.Ingredient17, meal.Measure17);
        AddIngredient(ingredients, meal.Ingredient18, meal.Measure18);
        AddIngredient(ingredients, meal.Ingredient19, meal.Measure19);
        AddIngredient(ingredients, meal.Ingredient20, meal.Measure20);

        if (ingredients.Count == 0)
        {
            ingredients.Add("No ingredients available.");
        }

        return ingredients;
    }

    private void AddIngredient(List<string> ingredients, string? ingredient, string? measure)
    {
        if (string.IsNullOrWhiteSpace(ingredient))
            return;

        string text = ingredient.Trim();

        if (!string.IsNullOrWhiteSpace(measure))
        {
            text = measure.Trim() + " " + text;
        }

        ingredients.Add(text);
    }

    private async void OnOnlineRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        Recipe? selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;

        if (selectedRecipe == null)
        {
            return;
        }

        await Navigation.PushAsync(new RecipeDetailsPage(selectedRecipe));

        OnlineRecipeList.SelectedItem = null;
    }

    private class MealDbResponse
    {
        [JsonPropertyName("meals")]
        public List<MealDbMeal>? Meals { get; set; }
    }

    private class MealDbMeal
    {
        [JsonPropertyName("strMeal")]
        public string? Name { get; set; }

        [JsonPropertyName("strCategory")]
        public string? Category { get; set; }

        [JsonPropertyName("strArea")]
        public string? Area { get; set; }

        [JsonPropertyName("strInstructions")]
        public string? Instructions { get; set; }

        [JsonPropertyName("strMealThumb")]
        public string? ImageUrl { get; set; }

        [JsonPropertyName("strIngredient1")] public string? Ingredient1 { get; set; }
        [JsonPropertyName("strIngredient2")] public string? Ingredient2 { get; set; }
        [JsonPropertyName("strIngredient3")] public string? Ingredient3 { get; set; }
        [JsonPropertyName("strIngredient4")] public string? Ingredient4 { get; set; }
        [JsonPropertyName("strIngredient5")] public string? Ingredient5 { get; set; }
        [JsonPropertyName("strIngredient6")] public string? Ingredient6 { get; set; }
        [JsonPropertyName("strIngredient7")] public string? Ingredient7 { get; set; }
        [JsonPropertyName("strIngredient8")] public string? Ingredient8 { get; set; }
        [JsonPropertyName("strIngredient9")] public string? Ingredient9 { get; set; }
        [JsonPropertyName("strIngredient10")] public string? Ingredient10 { get; set; }
        [JsonPropertyName("strIngredient11")] public string? Ingredient11 { get; set; }
        [JsonPropertyName("strIngredient12")] public string? Ingredient12 { get; set; }
        [JsonPropertyName("strIngredient13")] public string? Ingredient13 { get; set; }
        [JsonPropertyName("strIngredient14")] public string? Ingredient14 { get; set; }
        [JsonPropertyName("strIngredient15")] public string? Ingredient15 { get; set; }
        [JsonPropertyName("strIngredient16")] public string? Ingredient16 { get; set; }
        [JsonPropertyName("strIngredient17")] public string? Ingredient17 { get; set; }
        [JsonPropertyName("strIngredient18")] public string? Ingredient18 { get; set; }
        [JsonPropertyName("strIngredient19")] public string? Ingredient19 { get; set; }
        [JsonPropertyName("strIngredient20")] public string? Ingredient20 { get; set; }
        [JsonPropertyName("strMeasure1")] public string? Measure1 { get; set; }
        [JsonPropertyName("strMeasure2")] public string? Measure2 { get; set; }
        [JsonPropertyName("strMeasure3")] public string? Measure3 { get; set; }
        [JsonPropertyName("strMeasure4")] public string? Measure4 { get; set; }
        [JsonPropertyName("strMeasure5")] public string? Measure5 { get; set; }
        [JsonPropertyName("strMeasure6")] public string? Measure6 { get; set; }
        [JsonPropertyName("strMeasure7")] public string? Measure7 { get; set; }
        [JsonPropertyName("strMeasure8")] public string? Measure8 { get; set; }
        [JsonPropertyName("strMeasure9")] public string? Measure9 { get; set; }
        [JsonPropertyName("strMeasure10")] public string? Measure10 { get; set; }
        [JsonPropertyName("strMeasure11")] public string? Measure11 { get; set; }
        [JsonPropertyName("strMeasure12")] public string? Measure12 { get; set; }
        [JsonPropertyName("strMeasure13")] public string? Measure13 { get; set; }
        [JsonPropertyName("strMeasure14")] public string? Measure14 { get; set; }
        [JsonPropertyName("strMeasure15")] public string? Measure15 { get; set; }
        [JsonPropertyName("strMeasure16")] public string? Measure16 { get; set; }
        [JsonPropertyName("strMeasure17")] public string? Measure17 { get; set; }
        [JsonPropertyName("strMeasure18")] public string? Measure18 { get; set; }
        [JsonPropertyName("strMeasure19")] public string? Measure19 { get; set; }
        [JsonPropertyName("strMeasure20")] public string? Measure20 { get; set; }
    }
}
