using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class AdvancedOperationsPage : ContentPage
    {
        public AdvancedOperationsPage()
        {
            InitializeComponent();
        }

        private void OnPowerClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num) && double.TryParse(input2.Text, out var power))
            {
                var result = Math.Pow(num, power);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawne liczby", "OK");
            }
        }

        private void OnSqrtClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num))
            {
                var result = Math.Sqrt(num);
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawną liczbę", "OK");
            }
        }

        private void OnLogClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num))
            {
                var result = Math.Log(num);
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
