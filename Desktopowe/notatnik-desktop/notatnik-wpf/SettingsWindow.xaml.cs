using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using IOPath = System.IO.Path;

namespace notatnik_wpf
{
    public partial class SettingsWindow : Window
    {
        private readonly string settingsPath;
        private readonly MainWindow mainWindow;

        public SettingsWindow(MainWindow owner)
        {
            InitializeComponent();
            mainWindow = owner;
            Owner = owner;
            
            // Zmiana lokalizacji pliku ustawień na folder aplikacji
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            settingsPath = IOPath.Combine(appDirectory, "ustawienia.ini");

            LoadSettings();
        }

        private void LoadSettings()
        {
            if (File.Exists(settingsPath))
            {
                string[] settings = File.ReadAllLines(settingsPath);
                foreach (string setting in settings)
                {
                    string[] parts = setting.Split('=');
                    if (parts.Length != 2) continue;

                    switch (parts[0].Trim())
                    {
                        case "FontSize":
                            SelectComboBoxItem(FontSizeComboBox, parts[1].Trim());
                            break;
                        case "FontColor":
                            SelectComboBoxItem(FontColorComboBox, parts[1].Trim());
                            break;
                        case "FontFamily":
                            SelectComboBoxItem(FontFamilyComboBox, parts[1].Trim());
                            break;
                        case "Theme":
                            SelectComboBoxItem(ThemeComboBox, parts[1].Trim());
                            break;
                    }
                }
            }
            else
            {
                // Domyślne wartości
                FontSizeComboBox.SelectedIndex = 2; // 12
                FontColorComboBox.SelectedIndex = 0; // Czarny
                FontFamilyComboBox.SelectedIndex = 0; // Arial
                ThemeComboBox.SelectedIndex = 0; // Jasny
            }
        }

        private void SelectComboBoxItem(ComboBox comboBox, string value)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var settings = new[]
                {
                    $"FontSize={(FontSizeComboBox.SelectedItem as ComboBoxItem)?.Content}",
                    $"FontColor={(FontColorComboBox.SelectedItem as ComboBoxItem)?.Content}",
                    $"FontFamily={(FontFamilyComboBox.SelectedItem as ComboBoxItem)?.Content}",
                    $"Theme={(ThemeComboBox.SelectedItem as ComboBoxItem)?.Content}"
                };

                File.WriteAllLines(settingsPath, settings);
                ApplySettings();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zapisywania ustawień: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void ApplySettings()
        {
            // Zastosuj ustawienia czcionki
            if (FontSizeComboBox.SelectedItem is ComboBoxItem fontSizeItem)
            {
                double fontSize = double.Parse(fontSizeItem.Content.ToString());
                mainWindow.ApplyFontSize(fontSize);
            }

            if (FontColorComboBox.SelectedItem is ComboBoxItem fontColorItem)
            {
                Color color = GetColorFromName(fontColorItem.Content.ToString());
                mainWindow.ApplyFontColor(color);
            }

            if (FontFamilyComboBox.SelectedItem is ComboBoxItem fontFamilyItem)
            {
                mainWindow.ApplyFontFamily(fontFamilyItem.Content.ToString());
            }

            // Zastosuj motyw
            if (ThemeComboBox.SelectedItem is ComboBoxItem themeItem)
            {
                bool isDarkTheme = themeItem.Content.ToString() == "Ciemny";
                mainWindow.ApplyTheme(isDarkTheme);
            }
        }

        private Color GetColorFromName(string colorName)
        {
            return colorName switch
            {
                "Czarny" => Colors.Black,
                "Niebieski" => Colors.Blue,
                "Czerwony" => Colors.Red,
                "Zielony" => Colors.Green,
                _ => Colors.Black
            };
        }
    }
} 