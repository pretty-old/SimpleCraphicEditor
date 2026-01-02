using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GraphicEditor.Options;

namespace GraphicEditor.Tools
{
    public enum ShapeType
    {
        Rectangle,
        Ellipse
    }

    public class ShapeTool : ITool
    {
        private readonly Canvas _canvas;
        private readonly Image _image;
        private WriteableBitmap _bitmap;
        private Shape? _currentShape;
        private Point _startPoint;

        public ShapeType SelectedShape { get; set; } = ShapeType.Rectangle;
        public Color StrokeColor { get; set; } = Colors.Black;
        public Color FillColor { get; set; } = Colors.Transparent;
        public double StrokeThickness { get; set; } = 2;

        public ShapeTool(Canvas canvas, Image image)
        {
            _canvas = canvas;
            _image = image;
            _bitmap = _image.Source as WriteableBitmap ?? CreateEmptyBitmap();
            _image.Source = _bitmap;
        }

        private WriteableBitmap CreateEmptyBitmap()
        {
            int width = (int)_image.ActualWidth;
            int height = (int)_image.ActualHeight;
            if (width <= 0) width = 400;
            if (height <= 0) height = 300;

            var bmp = new WriteableBitmap(width, height, 96, 96, PixelFormats.Bgra32, null);

            byte[] pixels = new byte[width * height * 4];
            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i + 0] = 255; // B
                pixels[i + 1] = 255; // G
                pixels[i + 2] = 255; // R
                pixels[i + 3] = 255; // A
            }
            bmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            return bmp;
        }

        public void Activate() { }
        public void Deactivate()
        {
            if (_currentShape != null)
            {
                _canvas.Children.Remove(_currentShape);
                _currentShape = null;
            }
        }

        public void OnMouseDown(Point p)
        {
            _startPoint = p;

            _currentShape = SelectedShape switch
            {
                ShapeType.Rectangle => new Rectangle(),
                ShapeType.Ellipse => new Ellipse(),
                _ => new Rectangle()
            };

            _currentShape.Stroke = new SolidColorBrush(StrokeColor);
            _currentShape.StrokeThickness = StrokeThickness;
            _currentShape.Fill = new SolidColorBrush(FillColor);

            Canvas.SetLeft(_currentShape, p.X);
            Canvas.SetTop(_currentShape, p.Y);

            _canvas.Children.Add(_currentShape);
        }

        public void OnMouseMove(Point p)
        {
            if (_currentShape == null) return;

            double x = Math.Min(p.X, _startPoint.X);
            double y = Math.Min(p.Y, _startPoint.Y);
            double w = Math.Abs(p.X - _startPoint.X);
            double h = Math.Abs(p.Y - _startPoint.Y);

            _currentShape.Width = w;
            _currentShape.Height = h;

            Canvas.SetLeft(_currentShape, x);
            Canvas.SetTop(_currentShape, y);
        }

        public void OnMouseUp(Point p)
        {
            if (_currentShape == null) return;

            BakeShapeToBitmap(_currentShape);

            _canvas.Children.Remove(_currentShape);
            _currentShape = null;
        }

        private void BakeShapeToBitmap(Shape shape)
        {
            var dv = new DrawingVisual();
            using (var dc = dv.RenderOpen())
            {
                // Рисуем текущее содержимое bitmap
                dc.DrawImage(_bitmap, new Rect(0, 0, _bitmap.PixelWidth, _bitmap.PixelHeight));

                double left = Canvas.GetLeft(shape);
                double top = Canvas.GetTop(shape);

                if (shape is Rectangle)
                {
                    dc.DrawRectangle(shape.Fill, new Pen(shape.Stroke, shape.StrokeThickness),
                        new Rect(left, top, shape.Width, shape.Height));
                }
                else if (shape is Ellipse)
                {
                    dc.DrawEllipse(shape.Fill, new Pen(shape.Stroke, shape.StrokeThickness),
                        new Point(left + shape.Width / 2, top + shape.Height / 2),
                        shape.Width / 2, shape.Height / 2);
                }
            }

            var rtb = new RenderTargetBitmap(_bitmap.PixelWidth, _bitmap.PixelHeight, 96, 96, PixelFormats.Pbgra32);
            rtb.Render(dv);
            _bitmap = new WriteableBitmap(rtb);
            _image.Source = _bitmap;
        }

        public void SubscribeOptions(ShapeOptions options)
        {
            options.ShapeChanged += s => SelectedShape = s;
            options.StrokeColorChanged += c => StrokeColor = c;
            options.FillColorChanged += c => FillColor = c;
        }
    }
}
