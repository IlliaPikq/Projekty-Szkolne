using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class TrigonometryPage : ContentPage
    {
        public TrigonometryPage()
        {
            InitializeComponent();
        }

        private void OnSinClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var angle))
            {
                var result = Math.Sin(angle * Math.PI / 180); 
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnCosClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var angle))
            {
                var result = Math.Cos(angle * Math.PI / 180);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnTanClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var angle))
            {
                var result = Math.Tan(angle * Math.PI / 180);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnCtgClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var angle))
            {
                var result = 1 / Math.Tan(angle * Math.PI / 180);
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

