namespace FankamApp.Pages;

public partial class ConnexionPage : ContentPage
{
    private bool _isPasswordVisible = false;

    public ConnexionPage()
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

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // TODO: Implement login logic
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private async void OnForgotPasswordTapped(object sender, EventArgs e)
    {
        await DisplayAlert("Mot de passe oublié", "Fonctionnalité à venir", "OK");
    }

    private async void OnSignUpTapped(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//InscriptionPage");
    }
}

