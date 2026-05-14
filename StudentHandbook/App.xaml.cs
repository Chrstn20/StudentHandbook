using Microsoft.Extensions.DependencyInjection;

namespace StudentHandbook
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Layered Change: Set the starting page with Navigation support
            // This ensures you can use "Navigation.PushAsync" in your other pages.
            MainPage = new NavigationPage(new MainPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Update: Return the MainPage we just defined instead of just AppShell
            return new Window(MainPage);
        }
    }
}