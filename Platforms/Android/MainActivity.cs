using Android.App;
using Android.Content.PM;
using Android.OS;
using Android.Views;

namespace FankamApp
{
    [Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, LaunchMode = LaunchMode.SingleTop, ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
    public class MainActivity : MauiAppCompatActivity
    {
        protected override void OnCreate(Bundle? savedInstanceState)
        {
            base.OnCreate(savedInstanceState);

            // Hide the status bar and navigation bar
            if (Window != null)
            {
                Window.SetFlags(WindowManagerFlags.Fullscreen, WindowManagerFlags.Fullscreen);
                
                // Hide navigation bar
                if (Build.VERSION.SdkInt >= BuildVersionCodes.R)
                {
                    Window.InsetsController?.Hide(WindowInsets.Type.NavigationBars());
                }
                else
                {
                    var decorView = Window.DecorView;
                    var uiOptions = decorView.SystemUiFlags;
                    uiOptions |= SystemUiFlags.HideNavigation;
                    decorView.SystemUiFlags = uiOptions;
                }
            }
        }
    }
}
