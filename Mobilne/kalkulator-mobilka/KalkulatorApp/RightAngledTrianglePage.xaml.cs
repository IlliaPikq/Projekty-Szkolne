using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class RightAngledTrianglePage : ContentPage
    {
        public RightAngledTrianglePage()
        {
            InitializeComponent();
        }

       
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(sideAEntry.Text, out double sideA) && double.TryParse(sideBEntry.Text, out double sideB))
            {
                double area = (sideA * sideB) / 2;  
                double hypotenuse = Math.Sqrt(Math.Pow(sideA, 2) + Math.Pow(sideB, 2));  
                double perimeter = sideA + sideB + hypotenuse;  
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
