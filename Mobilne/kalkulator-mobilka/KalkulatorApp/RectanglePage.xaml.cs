using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class RectanglePage : ContentPage
    {
        public RectanglePage()
        {
            InitializeComponent();
        }

        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(length.Text, out var l) && double.TryParse(width.Text, out var w))
            {
                var area = l * w; 
                var perimeter = 2 * (l + w); 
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
