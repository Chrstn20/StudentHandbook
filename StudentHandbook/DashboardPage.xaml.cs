namespace StudentHandbook
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
        }

        private async void OnWelcomeClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new WelcomePage());
        }

        private async void OnProfileClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new StudentProfilePage());
        }

        // Fix for "OnPoliciesClicked"
        private async void OnPoliciesClicked(object sender, EventArgs e)
        {
            // This will handle Article Two from IMG_20260515_010131_862.jpg
            await DisplayAlertAsync("Notice", "Ala pang laman.", "OK");
        }

        // Fix for "OnPhilosophyClicked"
        private async void OnPhilosophyClicked(object sender, EventArgs e)
        {
            // This will handle Article One from IMG_20260515_010131_862.jpg
            await DisplayAlertAsync("Notice", "a pang laman.", "OK");
        }
    }
}