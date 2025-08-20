using Microsoft.Maui.Controls;
using System.Buffers.Text;

namespace KalkulatorApp
{
    public partial class TrapezoidPage : ContentPage
    {
        public TrapezoidPage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(base1.Text, out var b1) && double.TryParse(base2.Text, out var b2) && double.TryParse(height.Text, out var h))
            {
                var area = 0.5 * (b1 + b2) * h; 
                
                var side = Math.Sqrt(Math.Pow((b2 - b1) / 2, 2) + Math.Pow(h, 2));
                var perimeter = b1 + b2 + 2 * side; 
                DisplayAlert("Wynik", $"Pole: {area}\nObwód: {perimeter}", "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawne liczby", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
