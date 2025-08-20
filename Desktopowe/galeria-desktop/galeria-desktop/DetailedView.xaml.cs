using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace galeria_desktop
{
    public partial class DetailedView : Window
    {
        private List<string> _imagePaths;
        private int _currentIndex;

        public DetailedView(List<string> imagePaths, int initialIndex)
        {
            InitializeComponent();

            _imagePaths = imagePaths;
            _currentIndex = initialIndex;

            // Load and display images
            LoadThumbnails();
            DisplayMainImage(_currentIndex);
        }

        private void LoadThumbnails()
        {
            thumbnailPanel.Children.Clear();

            for (int i = 0; i < _imagePaths.Count; i++)
            {
                try
                {
                    // Create image
                    Image img = new Image();
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(_imagePaths[i]);
                    bitmap.DecodePixelWidth = 100; // Set thumbnail width
                    bitmap.EndInit();
                    img.Source = bitmap;
                    img.Width = 100;
                    img.Height = 100;
                    img.Margin = new Thickness(5);
                    img.Cursor = System.Windows.Input.Cursors.Hand;
                    img.Tag = i; // Store index in Tag property

                    // Create border for better appearance
                    Border border = new Border();
                    border.Child = img;
                    border.BorderThickness = new Thickness(1);
                    border.BorderBrush = System.Windows.Media.Brushes.Gray;
                    border.Margin = new Thickness(5);

                    // Add click event
                    img.MouseLeftButtonDown += Thumbnail_MouseLeftButtonDown;

                    // Add to thumbnail panel
                    thumbnailPanel.Children.Add(border);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading thumbnail: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DisplayMainImage(int index)
        {
            try
            {
                // Validate index
                if (_imagePaths.Count == 0)
                    return;

                // Ensure index is within bounds
                _currentIndex = (index + _imagePaths.Count) % _imagePaths.Count;

                // Load main image
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(_imagePaths[_currentIndex]);
                bitmap.EndInit();
                mainImage.Source = bitmap;

                // Update title
                this.Title = $"Galeria - Image {_currentIndex + 1} of {_imagePaths.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Thumbnail_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Image clickedImage = sender as Image;
                if (clickedImage != null && clickedImage.Tag != null)
                {
                    int index = (int)clickedImage.Tag;
                    DisplayMainImage(index);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting thumbnail: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            DisplayMainImage(_currentIndex - 1);
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            DisplayMainImage(_currentIndex + 1);
        }
    }
}