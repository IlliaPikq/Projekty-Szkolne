using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class IsoscelesTrianglePage : ContentPage
    {
        public IsoscelesTrianglePage()
        {
            InitializeComponent();
        }

        
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(sideEntry.Text, out double side) && double.TryParse(baseEntry.Text, out double baseLength))
            {
                double area = (baseLength * Math.Sqrt(Math.Pow(side, 2) - Math.Pow(baseLength / 2, 2))) / 2;
                double perimeter = 2 * side + baseLength;
                resultLabel.Text = $"Pole: {area}\nObwód: {perimeter}";
            }
            else
            {
                resultLabel.Text = "Proszę wprowadzić poprawne wartości.";
            }
        }

        
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}


