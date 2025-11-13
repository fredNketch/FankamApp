namespace FankamApp.Pages;

public partial class InscriptionPage : ContentPage
{
    private bool _isPasswordVisible = true;
    private bool _isConfirmPasswordVisible = false;

    public InscriptionPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//SplashScreenPage");
    }

    private void OnTogglePassword(object sender, EventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;
        PasswordEntry.IsPassword = !_isPasswordVisible;
    }

    private void OnToggleConfirmPassword(object sender, EventArgs e)
    {
        _isConfirmPasswordVisible = !_isConfirmPasswordVisible;
        ConfirmPasswordEntry.IsPassword = !_isConfirmPasswordVisible;
    }

    private async void OnSignUpClicked(object sender, EventArgs e)
    {
        // TODO: Implement sign up logic
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void OnLoginTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ConnexionPage");
    }
}

