using Conda_AI.Model;
using Newtonsoft.Json;

namespace Conda_AI.View;

public partial class OnBoardingPage : ContentPage
{
    public OnBoardingPage()
    {
        InitializeComponent();
    }

    private async void RegisterButton_OnClicked(object? sender, EventArgs e)
    {
        var userName = NameEntry.Text;
        
        if (string.IsNullOrWhiteSpace(userName))
        {
            await DisplayAlert("Error", "Please enter a valid name.", "OK");
            return;
        }
        
        var user = new User(name: userName);
        var path = Path.Combine(FileSystem.AppDataDirectory, "user.json");
        try
        {
            var json = JsonConvert.SerializeObject(user);
            await File.WriteAllTextAsync(path, json);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to save user data: {ex.Message}", "OK");
            return;
        }
        
        await Shell.Current.GoToAsync(nameof(MainPage));
    }
}