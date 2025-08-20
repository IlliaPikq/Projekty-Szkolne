using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace galeria_desktop
{
    public partial class MainWindow : Window
    {
        // List to store image paths
        public List<string> ImagePaths { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            LoadImages();
        }

        private void LoadImages()
        {
            try
            {
                // Initialize image paths list
                ImagePaths = new List<string>();

                // Get paths to the images directory
                string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string imagesDirectory = System.IO.Path.Combine(currentDirectory, "Images");

                // Create directory if it doesn't exist
                if (!Directory.Exists(imagesDirectory))
                {
                    Directory.CreateDirectory(imagesDirectory);
                    MessageBox.Show("Images directory created. Please add your images to the directory and restart the application.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Get all image files (jpg, png, etc.)
                string[] imageFiles = Directory.GetFiles(imagesDirectory, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(file => file.ToLower().EndsWith(".jpg") || file.ToLower().EndsWith(".jpeg") ||
                                  file.ToLower().EndsWith(".png") || file.ToLower().EndsWith(".gif") ||
                                  file.ToLower().EndsWith(".bmp")).ToArray();

                if (imageFiles.Length < 1)
                {
                    MessageBox.Show("No images found in the Images directory. Please add images and restart the application.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // Add images to the list and create thumbnails
                foreach (string imagePath in imageFiles)
                {
                    ImagePaths.Add(imagePath);
                    CreateThumbnail(imagePath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading images: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateThumbnail(string imagePath)
        {
            try
            {
                // Create image
                Image img = new Image();
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(imagePath);
                bitmap.DecodePixelWidth = 100; // Set thumbnail width
                bitmap.EndInit();
                img.Source = bitmap;
                img.Width = 100;
                img.Height = 100;
                img.Margin = new Thickness(5);
                img.Cursor = System.Windows.Input.Cursors.Hand;
                img.Tag = imagePath; // Store path in Tag property

                // Create border for better appearance
                Border border = new Border();
                border.Child = img;
                border.BorderThickness = new Thickness(1);
                border.BorderBrush = System.Windows.Media.Brushes.Gray;
                border.Margin = new Thickness(5);

                // Add click event
                img.MouseLeftButtonDown += Img_MouseLeftButtonDown;

                // Add to gallery
                galleryWrapPanel.Children.Add(border);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating thumbnail: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Img_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                Image clickedImage = sender as Image;
                if (clickedImage != null && clickedImage.Tag != null)
                {
                    string imagePath = clickedImage.Tag.ToString();
                    int imageIndex = ImagePaths.IndexOf(imagePath);

                    // Open detailed view
                    DetailedView detailedView = new DetailedView(ImagePaths, imageIndex);
                    detailedView.Owner = this;
                    detailedView.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening image: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}