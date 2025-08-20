using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class EquilateralTrianglePage : ContentPage
    {
        public EquilateralTrianglePage()
        {
            InitializeComponent();
        }

       
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(sideEntry.Text, out double side))
            {
                double area = (Math.Sqrt(3) / 4) * Math.Pow(side, 2);  
                double perimeter = 3 * side;  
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
