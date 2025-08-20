using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace paint_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private enum DrawingTool
        {
            Pencil,
            Eraser,
            Line,
            Rectangle,
            Ellipse
        }

        private DrawingTool currentTool = DrawingTool.Pencil;
        private Point startPoint;
        private Shape currentShape;
        private bool isDrawing = false;
        private double currentThickness = 1;
        private Color currentColor = Colors.Black;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Pencil_Click(object sender, RoutedEventArgs e)
        {
            currentTool = DrawingTool.Pencil;
        }

        private void Eraser_Click(object sender, RoutedEventArgs e)
        {
            currentTool = DrawingTool.Eraser;
        }

        private void Line_Click(object sender, RoutedEventArgs e)
        {
            currentTool = DrawingTool.Line;
        }

        private void Rectangle_Click(object sender, RoutedEventArgs e)
        {
            currentTool = DrawingTool.Rectangle;
        }

        private void Ellipse_Click(object sender, RoutedEventArgs e)
        {
            currentTool = DrawingTool.Ellipse;
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            var colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == true)
            {
                currentColor = colorDialog.SelectedColor;
            }
        }

        private void Thickness_Click(object sender, RoutedEventArgs e)
        {
            if (sender is MenuItem menuItem && double.TryParse(menuItem.Header.ToString(), out double thickness))
            {
                currentThickness = thickness;
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            DrawingCanvas.Children.Clear();
        }

        private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            isDrawing = true;
            startPoint = e.GetPosition(DrawingCanvas);

            if (currentTool == DrawingTool.Pencil || currentTool == DrawingTool.Eraser)
            {
                var line = new Line
                {
                    Stroke = currentTool == DrawingTool.Pencil ? new SolidColorBrush(currentColor) : new SolidColorBrush(Colors.White),
                    StrokeThickness = currentThickness,
                    X1 = startPoint.X,
                    Y1 = startPoint.Y,
                    X2 = startPoint.X,
                    Y2 = startPoint.Y
                };
                DrawingCanvas.Children.Add(line);
                currentShape = line;
            }
            else
            {
                switch (currentTool)
                {
                    case DrawingTool.Line:
                        currentShape = new Line
                        {
                            Stroke = new SolidColorBrush(currentColor),
                            StrokeThickness = currentThickness,
                            X1 = startPoint.X,
                            Y1 = startPoint.Y,
                            X2 = startPoint.X,
                            Y2 = startPoint.Y
                        };
                        break;
                    case DrawingTool.Rectangle:
                        currentShape = new Rectangle
                        {
                            Stroke = new SolidColorBrush(currentColor),
                            StrokeThickness = currentThickness,
                            Fill = Brushes.Transparent
                        };
                        Canvas.SetLeft(currentShape, startPoint.X);
                        Canvas.SetTop(currentShape, startPoint.Y);
                        break;
                    case DrawingTool.Ellipse:
                        currentShape = new Ellipse
                        {
                            Stroke = new SolidColorBrush(currentColor),
                            StrokeThickness = currentThickness,
                            Fill = Brushes.Transparent
                        };
                        Canvas.SetLeft(currentShape, startPoint.X);
                        Canvas.SetTop(currentShape, startPoint.Y);
                        break;
                }
                DrawingCanvas.Children.Add(currentShape);
            }
        }

        private void Canvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;

            Point currentPoint = e.GetPosition(DrawingCanvas);

            if (currentTool == DrawingTool.Pencil || currentTool == DrawingTool.Eraser)
            {
                if (currentShape is Line line)
                {
                    line.X2 = currentPoint.X;
                    line.Y2 = currentPoint.Y;

                    var newLine = new Line
                    {
                        Stroke = currentTool == DrawingTool.Pencil ? new SolidColorBrush(currentColor) : new SolidColorBrush(Colors.White),
                        StrokeThickness = currentThickness,
                        X1 = currentPoint.X,
                        Y1 = currentPoint.Y,
                        X2 = currentPoint.X,
                        Y2 = currentPoint.Y
                    };
                    DrawingCanvas.Children.Add(newLine);
                    currentShape = newLine;
                }
            }
            else if (currentShape != null)
            {
                double width = Math.Abs(currentPoint.X - startPoint.X);
                double height = Math.Abs(currentPoint.Y - startPoint.Y);

                if (currentShape is Line line)
                {
                    line.X2 = currentPoint.X;
                    line.Y2 = currentPoint.Y;
                }
                else if (currentShape is Rectangle rectangle)
                {
                    rectangle.Width = width;
                    rectangle.Height = height;
                    Canvas.SetLeft(rectangle, Math.Min(startPoint.X, currentPoint.X));
                    Canvas.SetTop(rectangle, Math.Min(startPoint.Y, currentPoint.Y));
                }
                else if (currentShape is Ellipse ellipse)
                {
                    ellipse.Width = width;
                    ellipse.Height = height;
                    Canvas.SetLeft(ellipse, Math.Min(startPoint.X, currentPoint.X));
                    Canvas.SetTop(ellipse, Math.Min(startPoint.Y, currentPoint.Y));
                }
            }
        }

        private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            isDrawing = false;
            currentShape = null;
        }
    }
}