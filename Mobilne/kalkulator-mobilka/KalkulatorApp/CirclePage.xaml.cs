using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class CirclePage : ContentPage
    {
        public CirclePage()
        {
            InitializeComponent();
        }

       
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(radiusEntry.Text, out double radius))
            {
                
                double area = Math.PI * Math.Pow(radius, 2);  
                double perimeter = 2 * Math.PI * radius;  
                resultLabel.Text = $"Pole: {area}\nObwód: {perimeter}";
            }
            else
            {
                resultLabel.Text = "Proszę wprowadzić poprawną wartość.";
            }
        }

        
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}

