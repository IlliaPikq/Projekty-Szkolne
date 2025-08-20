using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using System.Collections.Generic;

namespace canvas_mobilka
{
    public partial class MainPage : ContentPage
    {
        private readonly List<Shape> _shapes = new();
        private MyDraw _drawable;
        private string _currentShapeType = "Brush";
        private Shape _currentShape;
        private Color _currentColor = Colors.Black;
        private float _strokeSize = 5;
        private bool _fillShapes = false;

        private async void OnMenuClicked(object sender, EventArgs e)
        {
            string result = await DisplayActionSheet("Menu", "Cancel", null, "Narzędzia", "Grubość rysowania", "Kolor rysowania", "Wypełnij Figurę");

            switch (result)
            {
                case "Narzędzia":
                    await OpenToolsMenu();
                    break;
                case "Grubość rysowania":
                    await OpenStrokeSizeMenu();
                    break;
                case "Kolor rysowania":
                    await OpenColorMenu();
                    break;
                case "Wypełnij Figurę":
                    _fillShapes = !_fillShapes;
                    break;
            }
        }

        private async Task OpenToolsMenu()
        {
            string result = await DisplayActionSheet("Narzędzia", "Cancel", null, "Line", "Brush", "Rectangle", "Ellipse", "Eraser");
            if (!string.IsNullOrEmpty(result) && result != "Cancel")
            {
                ChangeShape(result);
            }
        }

        private async Task OpenStrokeSizeMenu()
        {
            string result = await DisplayActionSheet("Grubość rysowania", "Cancel", null, "1px", "5px", "9px", "13px");
            if (!string.IsNullOrEmpty(result) && result != "Cancel")
            {
                if (float.TryParse(result.Replace("px", ""), out float size))
                {
                    ChangeStrokeSize(size);
                }
            }
        }

        private async Task OpenColorMenu()
        {
            string result = await DisplayActionSheet("Kolor rysowania", "Cancel", null, "Black", "Red", "Blue", "Green");
            if (!string.IsNullOrEmpty(result) && result != "Cancel")
            {
                switch (result)
                {
                    case "Black":
                        ChangeColor(Colors.Black);
                        break;
                    case "Red":
                        ChangeColor(Colors.Red);
                        break;
                    case "Blue":
                        ChangeColor(Colors.Blue);
                        break;
                    case "Green":
                        ChangeColor(Colors.Green);
                        break;
                }
            }
        }

        public MainPage()
        {
            InitializeComponent();

            _drawable = new MyDraw(_shapes);
            graphicsView.Drawable = _drawable;
        }

        private void ChangeShape(string shapeType)
        {
            _currentShapeType = shapeType;
        }

        private void ChangeColor(Color color)
        {
            _currentColor = color;
        }

        private void ChangeStrokeSize(float size)
        {
            _strokeSize = size;
        }

        private void OnStartInteraction(object sender, TouchEventArgs e)
        {
            switch (_currentShapeType)
            {
                case "Line":
                    _currentShape = new StraightLine { StartPoint = e.Touches[0], EndPoint = e.Touches[0], Color = _currentColor, StrokeSize = _strokeSize };
                    break;
                case "Brush":
                    _currentShape = new BrushStroke { Points = { e.Touches[0] }, Color = _currentColor, StrokeSize = _strokeSize };
                    break;
                case "Rectangle":
                    _currentShape = new ColoredRectangle { StartPoint = e.Touches[0], EndPoint = e.Touches[0], Color = _currentColor, StrokeSize = _strokeSize, FillColor = _fillShapes ? _currentColor : Colors.Transparent };
                    break;
                case "Ellipse":
                    _currentShape = new ColoredEllipse { StartPoint = e.Touches[0], EndPoint = e.Touches[0], Color = _currentColor, StrokeSize = _strokeSize, FillColor = _fillShapes ? _currentColor : Colors.Transparent };
                    break;
                case "Eraser":
                    _currentShape = new BrushStroke { Points = { e.Touches[0] }, Color = Colors.Yellow, StrokeSize = _strokeSize }; // Kolor tła
                    break;
            }

            _shapes.Add(_currentShape);
            _drawable = new MyDraw(_shapes);
            graphicsView.Drawable = _drawable;

            graphicsView.Invalidate();
        }

        private void OnDragInteraction(object sender, TouchEventArgs e)
        {
            if (_currentShape is BrushStroke brush)
            {
                brush.Points.Add(e.Touches[0]);
            }
            else if (_currentShape is StraightLine line)
            {
                line.EndPoint = e.Touches[0];
            }
            else if (_currentShape is ColoredRectangle rectangle)
            {
                rectangle.EndPoint = e.Touches[0];
            }
            else if (_currentShape is ColoredEllipse ellipse)
            {
                ellipse.EndPoint = e.Touches[0];
            }

            graphicsView.Invalidate();
        }

        private void OnEndInteraction(object sender, TouchEventArgs e)
        {
            if (_currentShape is StraightLine line)
            {
                line.EndPoint = e.Touches[0];
            }
            else if (_currentShape is ColoredRectangle rectangle)
            {
                rectangle.EndPoint = e.Touches[0];
            }
            else if (_currentShape is ColoredEllipse ellipse)
            {
                ellipse.EndPoint = e.Touches[0];
            }
            graphicsView.Invalidate();
        }
    }

    public class StraightLine : Shape
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }
        public Color Color { get; set; } = Colors.Black;
        public float StrokeSize { get; set; } = 5;

        public override void Draw(ICanvas canvas)
        {
            canvas.StrokeColor = Color;
            canvas.StrokeSize = StrokeSize;
            canvas.DrawLine(StartPoint.X, StartPoint.Y, EndPoint.X, EndPoint.Y);
        }
    }

    public class BrushStroke : Shape
    {
        public List<PointF> Points { get; set; } = new();
        public Color Color { get; set; } = Colors.Black;
        public float StrokeSize { get; set; } = 5;

        public override void Draw(ICanvas canvas)
        {
            canvas.StrokeColor = Color;
            canvas.StrokeSize = StrokeSize;

            if (Points.Count < 2)
                return;

            var path = new PathF();
            path.MoveTo(Points[0].X, Points[0].Y);

            foreach (var point in Points)
            {
                path.LineTo(point.X, point.Y);
            }

            canvas.DrawPath(path);
        }
    }

    public class ColoredRectangle : Shape
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }
        public Color Color { get; set; } = Colors.Black;
        public float StrokeSize { get; set; } = 5;
        public Color FillColor { get; set; } = Colors.Transparent;

        public override void Draw(ICanvas canvas)
        {
            float x = Math.Min(StartPoint.X, EndPoint.X);
            float y = Math.Min(StartPoint.Y, EndPoint.Y);
            float width = Math.Abs(EndPoint.X - StartPoint.X);
            float height = Math.Abs(EndPoint.Y - StartPoint.Y);

            if (FillColor != Colors.Transparent)
            {
                canvas.FillColor = FillColor;
                canvas.FillRectangle(x, y, width, height);
            }

            canvas.StrokeColor = Color;
            canvas.StrokeSize = StrokeSize;
            canvas.DrawRectangle(x, y, width, height);
        }
    }

    public class ColoredEllipse : Shape
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }
        public Color Color { get; set; } = Colors.Black;
        public float StrokeSize { get; set; } = 5;
        public Color FillColor { get; set; } = Colors.Transparent;

        public override void Draw(ICanvas canvas)
        {
            float x = Math.Min(StartPoint.X, EndPoint.X);
            float y = Math.Min(StartPoint.Y, EndPoint.Y);
            float width = Math.Abs(EndPoint.X - StartPoint.X);
            float height = Math.Abs(EndPoint.Y - StartPoint.Y);

            if (FillColor != Colors.Transparent)
            {
                canvas.FillColor = FillColor;
                canvas.FillEllipse(x, y, width, height);
            }

            canvas.StrokeColor = Color;
            canvas.StrokeSize = StrokeSize;
            canvas.DrawEllipse(x, y, width, height);
        }
    }
}
