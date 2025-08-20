using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class TrianglesPage : ContentPage
    {
        public TrianglesPage()
        {
            InitializeComponent();
        }

       
        private async void OnEquilateralClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EquilateralTrianglePage());
        }

        
        private async void OnIsoscelesClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new IsoscelesTrianglePage());
        }

        
        private async void OnRightAngledClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RightAngledTrianglePage());
        }

        
        private async void OnAcuteClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AcuteTrianglePage());
        }

        
        private async void OnBasicClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BasicTrianglePage());
        }

        
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
