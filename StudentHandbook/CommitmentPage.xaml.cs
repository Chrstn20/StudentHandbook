namespace StudentHandbook
{
    public partial class CommitmentPage : ContentPage
    {
        public CommitmentPage()
        {
            InitializeComponent();
        }

        private async void OnEnterHandbookClicked(object sender, EventArgs e)
        {
            // 1. Show the confirmation to the student
            await DisplayAlertAsync("Success", "You have officially committed to the PWU CDCEC regulations.", "Enter");

            // 2. Navigate to the Dashboard
            // Make sure you have created 'DashboardPage.xaml' in your project
            // This replaces the entire stack with the Dashboard
            Application.Current.MainPage = new NavigationPage(new DashboardPage());
        }
    }
}