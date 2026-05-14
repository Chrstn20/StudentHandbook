namespace StudentHandbook
{
    public partial class StudentProfilePage : ContentPage
    {
        public StudentProfilePage()
        {
            InitializeComponent();
        }

        private async void OnNextClicked(object sender, EventArgs e)
        {
            // This moves the user to the Commitment Form page
            // Note: Ensure you have already created 'CommitmentPage.xaml'
            await Navigation.PushAsync(new CommitmentPage());
        }

        // This must be inside the StudentProfilePage class
        private async void OnSaveAndNavigateClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CommitmentPage());
        }

    }
}