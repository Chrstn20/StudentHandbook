namespace StudentHandbook
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnNextPageClicked(object sender, EventArgs e)
        {
            // This line tells the NavigationPage to slide in the new page
            // Make sure you have created 'StudentProfilePage.xaml' first!
            await Navigation.PushAsync(new StudentProfilePage());
        }
    }
}