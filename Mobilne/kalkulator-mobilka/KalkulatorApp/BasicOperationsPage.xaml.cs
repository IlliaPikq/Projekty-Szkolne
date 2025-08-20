using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class BasicOperationsPage : ContentPage
    {
        public BasicOperationsPage()
        {
            InitializeComponent();
        }

        private void OnAddClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num1) && double.TryParse(input2.Text, out var num2))
            {
                var result = num1 + num2;
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawne liczby", "OK");
            }
        }

        private void OnSubtractClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num1) && double.TryParse(input2.Text, out var num2))
            {
                var result = num1 - num2;
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawne liczby", "OK");
            }
        }

        private void OnMultiplyClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num1) && double.TryParse(input2.Text, out var num2))
            {
                var result = num1 * num2;
                DisplayAlert("Wynik", result.ToString(), "OK");
            }
            else
            {
                DisplayAlert("Błąd", "Proszę wprowadzić poprawne liczby", "OK");
            }
        }

        private void OnDivideClicked(object sender, EventArgs e)
        {
            if (double.TryParse(input1.Text, out var num1) && double.TryParse(input2.Text, out var num2))
            {
                if (num2 != 0)
                {
                    var result = num1 / num2;
                    DisplayAlert("Wynik", result.ToString(), "OK");
                }
                else
                {
                    DisplayAlert("Błąd", "Nie można dzielić przez zero", "OK");
                }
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

