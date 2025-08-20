using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnBasicOperationsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BasicOperationsPage());
        }

        private async void OnAdvancedOperationsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdvancedOperationsPage());
        }

        private async void OnRoundingClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RoundingPage());
        }

        private async void OnTrigonometryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TrigonometryPage());
        }

        private async void OnGeometryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new GeometryPage());
        }
    }
}

