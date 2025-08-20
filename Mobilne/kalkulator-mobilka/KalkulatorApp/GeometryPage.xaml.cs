using Microsoft.Maui.Controls;


namespace KalkulatorApp
{
    public partial class GeometryPage : ContentPage
    {
        public GeometryPage()
        {
            InitializeComponent();
        }

        private async void OnQuadrilateralsClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new QuadrilateralsPage());
        }

        private async void OnTrianglesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TrianglesPage());
        }

        private async void OnCircleClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CirclePage());
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}

