using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class AcuteTrianglePage : ContentPage
    {
        public AcuteTrianglePage()
        {
            InitializeComponent();
        }

        
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(sideAEntry.Text, out double sideA) &&
                double.TryParse(sideBEntry.Text, out double sideB) &&
                double.TryParse(angleCEntry.Text, out double angleC))
            {
                
                double angleCRadians = Math.PI * angleC / 180; 
                double area = 0.5 * sideA * sideB * Math.Sin(angleCRadians);
                double perimeter = sideA + sideB + Math.Sqrt(Math.Pow(sideA, 2) + Math.Pow(sideB, 2) - 2 * sideA * sideB * Math.Cos(angleCRadians));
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
