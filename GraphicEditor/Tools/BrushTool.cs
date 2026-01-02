using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GraphicEditor.Options;

namespace GraphicEditor.Tools;

public class Brush : ITool
{
    private readonly Canvas _canvas;
    private readonly Image _image;
    private WriteableBitmap _bitmap;
    private Polyline? _currentStroke;

    public Color Color { get; set; } = Colors.White;
    public double Thickness { get; set; } = 5;
    public string Name => "Brush";

    public Brush(Canvas canvas, Image image)
    {
        _canvas = canvas;
        _image = image;
        _bitmap = (WriteableBitmap)_image.Source;
    }

    public void Activate() { }

    public void Deactivate()
    {
        if (_currentStroke != null)
        {
            _canvas.Children.Remove(_currentStroke);
            _currentStroke = null;
        }
    }

    public void OnMouseDown(Point position)
    {
        _currentStroke = new Polyline
        {
            Stroke = new SolidColorBrush(Color),
            StrokeThickness = Thickness,
            StrokeStartLineCap = PenLineCap.Round,
            StrokeEndLineCap = PenLineCap.Round,
            StrokeLineJoin = PenLineJoin.Round
        };

        _currentStroke.Points.Add(position);
        _canvas.Children.Add(_currentStroke);
    }

    public void OnMouseMove(Point position)
    {
        if (_currentStroke == null) return;
        _currentStroke.Points.Add(position);
    }

    public void OnMouseUp(Point position)
    {
        if (_currentStroke == null) return;

        BakeStrokeToBitmap(_currentStroke);

        _canvas.Children.Remove(_currentStroke);
        _currentStroke = null;
    }
    private void BakeStrokeToBitmap(Polyline stroke)
    {
        var dv = new DrawingVisual();
        using (var dc = dv.RenderOpen())
        {
            dc.DrawImage(_bitmap, new Rect(0, 0, _bitmap.PixelWidth, _bitmap.PixelHeight));

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(stroke.Points[0], false, false);
                ctx.PolyLineTo(stroke.Points.Skip(1).ToList(), true, true);
            }

            dc.DrawGeometry(
                null,
                new Pen(stroke.Stroke, stroke.StrokeThickness)
                {
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round,
                    LineJoin = PenLineJoin.Round
                },
                geometry
            );
        }

        var rtb = new RenderTargetBitmap(
            _bitmap.PixelWidth,
            _bitmap.PixelHeight,
            96, 96,
            PixelFormats.Pbgra32);

        rtb.Render(dv);
        _bitmap = new WriteableBitmap(rtb);
        _image.Source = _bitmap;
    }
    public void SubscribeOptions(BrushOptions options)
    {
        options.ColorChanged += c => Color = c;
        options.SizeChanged += s => Thickness = s;
    }
}

