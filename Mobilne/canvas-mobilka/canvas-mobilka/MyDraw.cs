using System.Collections.Generic;
using Microsoft.Maui.Graphics;

namespace canvas_mobilka
{
    internal class MyDraw : IDrawable
    {
        private readonly List<Shape> _shapes = new(); 

        public MyDraw(List<Shape> shapes)
        {
            _shapes = shapes;
        }

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            canvas.FillColor = Colors.Yellow;
            canvas.FillRectangle(dirtyRect);

            foreach (var shape in _shapes)
            {
                shape.Draw(canvas);
            }
        }
    }

    public abstract class Shape
    {
        public abstract void Draw(ICanvas canvas);
    }

    public class Line : Shape
    {
        public List<PointF> Points { get; set; } = new();
        public override void Draw(ICanvas canvas)
        {
                canvas.StrokeColor = Colors.Black;
                canvas.StrokeSize = 5;
                canvas.StrokeDashPattern = null;

                var path = new PathF();
                path.MoveTo(Points[0].X, Points[0].Y);

                foreach (var point in Points)
                {
                    path.LineTo(point.X, point.Y);
                }

                canvas.DrawPath(path);
        }
    }

    public class Rectangle : Shape
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }
        public override void Draw(ICanvas canvas)
        {
                float x = Math.Min(StartPoint.X, EndPoint.X);
                float y = Math.Min(StartPoint.Y, EndPoint.Y);
                float width = Math.Abs(EndPoint.X - StartPoint.X);
                float height = Math.Abs(EndPoint.Y - StartPoint.Y);

                canvas.StrokeColor = Colors.Blue;
                canvas.StrokeSize = 4;
                canvas.DrawRectangle(x, y, width, height);
        }
    }

    public class Ellipse : Shape
    {
        public PointF StartPoint { get; set; }
        public PointF EndPoint { get; set; }
        public override void Draw(ICanvas canvas)
        {
                float x = Math.Min(StartPoint.X, EndPoint.X);
                float y = Math.Min(StartPoint.Y, EndPoint.Y);
                float width = Math.Abs(EndPoint.X - StartPoint.X);
                float height = Math.Abs(EndPoint.Y - StartPoint.Y);

                canvas.StrokeColor = Colors.Red;
                canvas.StrokeSize = 4;
                canvas.DrawEllipse(x, y, width, height);
        }
    }
}
