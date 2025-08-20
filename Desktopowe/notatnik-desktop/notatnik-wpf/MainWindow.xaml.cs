using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using IOPath = System.IO.Path;
using System.Collections.Generic;

namespace notatnik_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string notesDirectory;
        private readonly string settingsPath;
        private Color currentFontColor;
        private double currentFontSize;
        private string currentFontFamily;
        private bool isDarkTheme;

        public MainWindow()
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
                bool isDarkTheme = false;
                Color fontColor = Colors.Black;
                double fontSize = 12;
                string fontFamily = "Segoe UI";

                foreach (string setting in settings)
                {
                    string[] parts = setting.Split('=');
                    if (parts.Length != 2) continue;

                    switch (parts[0].Trim())
                    {
                        case "FontSize":
                            if (double.TryParse(parts[1].Trim(), out double size))
                                fontSize = size;
                            break;
                        case "FontColor":
                            fontColor = GetColorFromName(parts[1].Trim());
                            break;
                        case "FontFamily":
                            fontFamily = parts[1].Trim();
                            break;
                        case "Theme":
                            isDarkTheme = parts[1].Trim() == "Ciemny";
                            break;
                    }
                }

                // Zastosuj wszystkie ustawienia na raz
                ApplyTheme(isDarkTheme);
                ApplyFontColor(fontColor);
                ApplyFontSize(fontSize);
                ApplyFontFamily(fontFamily);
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

        public void ApplyFontSize(double size)
        {
            currentFontSize = size;
            foreach (var control in FindVisualChildren<TextBox>(this))
            {
                control.FontSize = size;
            }
        }

        public void ApplyFontColor(Color color)
        {
            try
            {
                currentFontColor = color;
                var brush = new SolidColorBrush(color);
                brush.Freeze(); // Optymalizacja wydajności

                // Aktualizacja koloru dla wszystkich kontrolek TextBox
                foreach (var control in FindVisualChildren<TextBox>(this))
                {
                    control.Foreground = brush;
                }

                // Aktualizacja koloru dla wszystkich kontrolek TextBlock
                foreach (var control in FindVisualChildren<TextBlock>(this))
                {
                    control.Foreground = brush;
                }

                // Aktualizacja koloru dla wszystkich kontrolek Label
                foreach (var control in FindVisualChildren<Label>(this))
                {
                    control.Foreground = brush;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Błąd podczas zmiany koloru: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void ApplyFontFamily(string fontFamily)
        {
            currentFontFamily = fontFamily;
            foreach (var control in FindVisualChildren<TextBox>(this))
            {
                control.FontFamily = new FontFamily(fontFamily);
            }
        }

        public void ApplyTheme(bool isDarkTheme)
        {
            this.isDarkTheme = isDarkTheme;
            var backgroundColor = isDarkTheme ? Colors.DarkGray : Colors.White;
            var foregroundColor = isDarkTheme ? Colors.White : Colors.Black;

            Background = new SolidColorBrush(backgroundColor);
            foreach (var control in FindVisualChildren<TextBox>(this))
            {
                control.Background = new SolidColorBrush(backgroundColor);
                control.Foreground = new SolidColorBrush(foregroundColor);
            }
        }

        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                        yield return (T)child;

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                        yield return childOfChild;
                }
            }
        }

        private void NewFile_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            MainContent.Children.Add(new FileEditor());
        }

        private void FileList_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var fileList = new StackPanel { Margin = new Thickness(10) };

            foreach (string file in Directory.GetFiles(notesDirectory, "*.txt"))
            {
                var button = new Button
                {
                    Content = IOPath.GetFileNameWithoutExtension(file),
                    Margin = new Thickness(0, 0, 0, 5),
                    Padding = new Thickness(5)
                };

                button.Click += (s, args) =>
                {
                    MainContent.Children.Clear();
                    var editor = new FileEditor();
                    editor.LoadFile(IOPath.GetFileName(file));
                    MainContent.Children.Add(editor);
                };

                fileList.Children.Add(button);
            }

            MainContent.Children.Add(fileList);
        }

        private void FontSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(this);
            settingsWindow.ShowDialog();
        }

        private void WindowSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new SettingsWindow(this);
            settingsWindow.ShowDialog();
        }
    }
}