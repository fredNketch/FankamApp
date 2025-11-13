namespace FankamApp.Pages;

public partial class AccueilPage : ContentPage
{
    public AccueilPage()
    {
        InitializeComponent();
    }

    private async void OnSearchFocused(object sender, FocusEventArgs e)
    {
        await Shell.Current.GoToAsync("//RecherchePage");
    }

    private async void OnSearchCompleted(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//RecherchePage");
    }

    private async void OnSearchIconClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//RecherchePage");
    }

    private async void OnSeeAllNewsTapped(object sender, EventArgs e)
    {
        // TODO: Navigate to all news page
        await DisplayAlert("Actualités", "Voir toutes les actualités", "OK");
    }

    private async void OnViewNewsClicked(object sender, EventArgs e)
    {
        // TODO: Navigate to news detail page
        await DisplayAlert("Article", "Voir l'article", "OK");
    }
}

