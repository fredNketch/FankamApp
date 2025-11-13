namespace FankamApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Register routes
            Routing.RegisterRoute("SplashScreenPage", typeof(Pages.SplashScreenPage));
            Routing.RegisterRoute("InscriptionPage", typeof(Pages.InscriptionPage));
            Routing.RegisterRoute("ConnexionPage", typeof(Pages.ConnexionPage));
            Routing.RegisterRoute("AccueilPage", typeof(Pages.AccueilPage));
            Routing.RegisterRoute("RecherchePage", typeof(Pages.RecherchePage));
        }
    }
}
