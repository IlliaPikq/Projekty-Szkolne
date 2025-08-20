using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class QuadrilateralsPage : ContentPage
    {
        public QuadrilateralsPage()
        {
            InitializeComponent();
        }

        
        private async void OnSquareClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new SquarePage());
        }

        
        private async void OnRectangleClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RectanglePage());
        }

        
        private async void OnTrapezoidClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new TrapezoidPage());
        }

        
        private async void OnParallelogramClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ParallelogramPage());
        }

      
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
