namespace FankamApp.Pages;

public partial class RecherchePage : ContentPage
{
    public RecherchePage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AccueilPage");
    }

    private void OnRemoveTag(object sender, EventArgs e)
    {
        // TODO: Remove tag from suggestions
        var label = sender as Label;
        if (label?.Parent is Grid grid && grid.Parent is Border border)
        {
            // Remove the tag visually
            // In a real app, you'd update a collection
        }
    }
}

