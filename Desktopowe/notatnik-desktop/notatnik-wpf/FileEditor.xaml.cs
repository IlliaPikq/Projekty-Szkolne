using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using IOPath = System.IO.Path;

namespace notatnik_wpf
{
    public partial class FileEditor : UserControl
    {
        private string currentFilePath;
        private readonly string notesDirectory;
        private readonly string settingsPath;

        public FileEditor()
        {
            InitializeComponent();
            notesDirectory = IOPath.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "My notes"
            );
            
            if (!Directory.Exists(notesDirectory))
            {
                Directory.CreateDirectory(notesDirectory);
            }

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
                            if (double.TryParse(parts[1].Trim(), out double fontSize))
                            {
                                FileNameTextBox.FontSize = fontSize;
                                ContentTextBox.FontSize = fontSize;
                            }
                            break;
                        case "FontColor":
                            var color = GetColorFromName(parts[1].Trim());
                            var brush = new SolidColorBrush(color);
                            brush.Freeze();
                            FileNameTextBox.Foreground = brush;
                            ContentTextBox.Foreground = brush;
                            break;
                        case "FontFamily":
                            var fontFamily = new FontFamily(parts[1].Trim());
                            FileNameTextBox.FontFamily = fontFamily;
                            ContentTextBox.FontFamily = fontFamily;
                            break;
                        case "Theme":
                            bool isDarkTheme = parts[1].Trim() == "Ciemny";
                            var backgroundColor = isDarkTheme ? Colors.DarkGray : Colors.White;
                            var foregroundColor = isDarkTheme ? Colors.White : Colors.Black;
                            FileNameTextBox.Background = new SolidColorBrush(backgroundColor);
                            ContentTextBox.Background = new SolidColorBrush(backgroundColor);
                            FileNameTextBox.Foreground = new SolidColorBrush(foregroundColor);
                            ContentTextBox.Foreground = new SolidColorBrush(foregroundColor);
                            break;
                    }
                }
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

        public void LoadFile(string fileName)
        {
            currentFilePath = IOPath.Combine(notesDirectory, fileName);
            FileNameTextBox.Text = IOPath.GetFileNameWithoutExtension(fileName);
            ContentTextBox.Text = File.ReadAllText(currentFilePath);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(FileNameTextBox.Text))
            {
                MessageBox.Show("Nazwa pliku nie może być pusta!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string newFilePath = IOPath.Combine(notesDirectory, FileNameTextBox.Text + ".txt");

            try
            {
                if (currentFilePath != null && currentFilePath != newFilePath && File.Exists(newFilePath))
                {
                    MessageBox.Show("Plik o takiej nazwie już istnieje!", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                File.WriteAllText(newFilePath, ContentTextBox.Text);
                currentFilePath = newFilePath;
                MessageBox.Show("Plik został zapisany pomyślnie!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                
                if (Parent is Grid mainContent)
                {
                    mainContent.Children.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Wystąpił błąd podczas zapisywania pliku: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
} 