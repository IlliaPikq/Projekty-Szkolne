using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class RoundingPage : ContentPage
    {
        public RoundingPage()
        {
            InitializeComponent();
        }

        private void OnRoundUpClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num))
            {
                var result = Math.Ceiling(num);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnRoundDownClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num))
            {
                var result = Math.Floor(num);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnRoundNearestClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num))
            {
                var result = Math.Round(num);
                DisplayAlert("Wynik", result.ToString(), "OK");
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
