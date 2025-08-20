using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace paint_wpf
{
    public partial class ColorDialog : Window
    {
        public System.Windows.Media.Color SelectedColor { get; private set; }

        public ColorDialog()
        {
            InitializeComponent();
            InitializeColors();
        }

        private void InitializeColors()
        {
            var colors = new List<ColorItem>
            {
                new ColorItem { Name = "Czarny", Brush = Brushes.Black },
                new ColorItem { Name = "Biały", Brush = Brushes.White },
                new ColorItem { Name = "Czerwony", Brush = Brushes.Red },
                new ColorItem { Name = "Zielony", Brush = Brushes.Green },
                new ColorItem { Name = "Niebieski", Brush = Brushes.Blue },
                new ColorItem { Name = "Żółty", Brush = Brushes.Yellow },
                new ColorItem { Name = "Fioletowy", Brush = Brushes.Purple },
                new ColorItem { Name = "Pomarańczowy", Brush = Brushes.Orange },
                new ColorItem { Name = "Różowy", Brush = Brushes.Pink },
                new ColorItem { Name = "Brązowy", Brush = Brushes.Brown }
            };

            ColorList.ItemsSource = colors;
        }

        private void ColorList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ColorList.SelectedItem is ColorItem selectedColor)
            {
                SelectedColor = ((SolidColorBrush)selectedColor.Brush).Color;
            }
        }

        private void OK_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }

    public class ColorItem
    {
        public string Name { get; set; }
        public Brush Brush { get; set; }
    }
} 