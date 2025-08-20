using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class SquarePage : ContentPage
    {
        public SquarePage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(side.Text, out var s))
            {
                var area = s * s; 
                var perimeter = 4 * s; 
                DisplayAlert("Wynik", $"Pole: {area}\nObwód: {perimeter}", "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
