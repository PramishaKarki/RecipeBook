using RecipeBook.Managers;

namespace RecipeBook;

public partial class App : Application
{
    public static RecipeManager Manager = new RecipeManager();
    public App()
    {
        InitializeComponent();
        MainPage = new AppShell();
    }
}