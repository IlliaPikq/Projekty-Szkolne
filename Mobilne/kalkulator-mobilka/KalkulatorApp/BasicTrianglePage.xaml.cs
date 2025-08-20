using Microsoft.Maui.Controls;

namespace KalkulatorApp
{
    public partial class BasicTrianglePage : ContentPage
    {
        public BasicTrianglePage()
        {
            InitializeComponent();
        }

       
        private void OnCalculateClicked(object sender, EventArgs e)
        {
            if (double.TryParse(baseEntry.Text, out double baseLength) &&
                double.TryParse(heightEntry.Text, out double height))
            {
                
                double area = (baseLength * height) / 2;

               
                double perimeter = 0;
                if (double.TryParse(sideBEntry.Text, out double sideB))
                {
                   
                    perimeter = baseLength + sideB + Math.Sqrt(Math.Pow(baseLength, 2) + Math.Pow(sideB, 2));
                    resultLabel.Text = $"Pole: {area}\nObwód: {perimeter}";
                }
                else
                {
                    resultLabel.Text = $"Pole: {area}\nObwód: Niewiadomy (brak drugiego boku)";
                }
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


