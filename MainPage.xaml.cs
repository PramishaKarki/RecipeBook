using RecipeBook.Managers;
using RecipeBook.Recipes;

namespace RecipeBook;

public partial class MainPage : ContentPage
{
    RecipeManager manager;

    public MainPage()
    {
        InitializeComponent();
        manager = App.Manager;

        LoadCountryFilter();
        ApplyFilters();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        LoadCountryFilter();
        ApplyFilters();
    }

    private void LoadCountryFilter()
    {
        string? selectedCountry = CountryPicker.SelectedItem as string;

        List<string> countries = manager.AllRecipes
            .Select(r => r.Country)
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        countries.Insert(0, "All Countries");

        CountryPicker.ItemsSource = countries;

        if (!string.IsNullOrWhiteSpace(selectedCountry) && countries.Contains(selectedCountry))
        {
            CountryPicker.SelectedItem = selectedCountry;
        }
        else
        {
            CountryPicker.SelectedItem = "All Countries";
        }
    }

    private void ApplyFilters()
    {
        string query = SearchEntry.Text;

        if (query == null)
        {
            query = "";
        }

        query = query.Trim().ToLower();

        string? selectedCountry = CountryPicker.SelectedItem as string;

        IEnumerable<Recipe> results = manager.AllRecipes;

        if (!string.IsNullOrWhiteSpace(selectedCountry) && selectedCountry != "All Countries")
        {
            results = results.Where(r => r.Country.ToLower() == selectedCountry.ToLower());
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            results = results.Where(r => r.Name.ToLower().StartsWith(query));
        }

        List<Recipe> filteredRecipes = results.ToList();
        RecipeList.ItemsSource = null;
        RecipeList.ItemsSource = filteredRecipes;

        NoItemsLabel.IsVisible = filteredRecipes.Count == 0;
        RecipeList.IsVisible = filteredRecipes.Count > 0;
    }

    private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void OnFilterClicked(object sender, EventArgs e)
    {
        CountryPicker.IsVisible = !CountryPicker.IsVisible;
    }

    private void OnCountryFilterChanged(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private async void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        Recipe? selectedRecipe = e.CurrentSelection.FirstOrDefault() as Recipe;

        if (selectedRecipe == null)
        {
            return;
        }

        await Navigation.PushAsync(new RecipeDetailsPage(selectedRecipe));
        RecipeList.SelectedItem = null;
    }

    private async void OnViewFavoritesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new FavoritesPage());
    }

    private async void OnAddRecipeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddRecipePage());
    }

    private async void OnViewMyRecipesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new MyRecipesPage());
    }

    private async void OnFindOnlineRecipesClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new OnlineRecipesPage());
    }
}