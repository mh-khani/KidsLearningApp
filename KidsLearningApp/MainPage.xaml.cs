namespace KidsLearningApp
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            var bt = sender as ImageButton;
            var command = bt.CommandParameter.ToString();
            Navigation.PushAsync(new KisDetailPage(command));
        }
    }
}
