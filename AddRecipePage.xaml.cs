using RecipeBook.Recipes;

namespace RecipeBook;

public partial class AddRecipePage : ContentPage
{
    private string selectedImagePath = "";

    public AddRecipePage()
    {
        InitializeComponent();
    }

    private async void ChooseImage_Clicked(object sender, EventArgs e)
    {
        try
        {
            FileResult? result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a recipe image",
                FileTypes = FilePickerFileType.Images
            });

            if (result != null)
            {
                selectedImagePath = result.FullPath;

                SelectedImage.Source = ImageSource.FromFile(selectedImagePath);
                SelectedImage.IsVisible = true;
            }
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Error", "Could not select an image.", "OK");
        }
    }

    private async void SaveRecipe_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(NameEntry.Text) ||
            string.IsNullOrWhiteSpace(CountryEntry.Text) ||
            string.IsNullOrWhiteSpace(DescriptionEditor.Text) ||
            string.IsNullOrWhiteSpace(IngredientsEditor.Text) ||
            string.IsNullOrWhiteSpace(StepsEditor.Text))
        {
            await DisplayAlertAsync("Invalid Input", "Please fill in all required fields.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(selectedImagePath))
        {
            await DisplayAlertAsync("Invalid Input", "Please choose a recipe image.", "OK");
            return;
        }

        UserRecipe newRecipe = new UserRecipe
        {
            Name = NameEntry.Text,
            Country = CountryEntry.Text,
            Description = DescriptionEditor.Text,
            Ingredients = IngredientsEditor.Text
                .Split('\n')
                .Select(i => i.Trim())
                .Where(i => i.Length > 0)
                .ToList(),
            Steps = StepsEditor.Text
                .Split('\n')
                .Select(s => s.Trim())
                .Where(s => s.Length > 0)
                .ToList(),
            ImagePath = selectedImagePath
        };

        App.Manager.AddRecipe(newRecipe);

        await DisplayAlertAsync("Saved", "Your recipe was added.", "OK");

        await Navigation.PopAsync();
    }

    private async void Back_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private async void Discard_Clicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlertAsync(
            "Discard Recipe",
            "Are you sure you want to discard this recipe?",
            "Yes",
            "No");

        if (confirm)
        {
            await Navigation.PopAsync();
        }
    }
}