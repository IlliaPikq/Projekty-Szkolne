using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class ParallelogramPage : ContentPage
    {
        public ParallelogramPage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(baseParallelogram.Text, out var b) && double.TryParse(heightParallelogram.Text, out var h))
            {
                var area = b * h; 
                var perimeter = 2 * (b + h); 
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
