using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using GraphicEditor.Options;
using GraphicEditor.Tools;
using Brush = GraphicEditor.Tools.Brush;

namespace GraphicEditor;

public partial class MainWindow : Window
{
    
    private const double ZoomStep = 0.1;
    private const double MinZoom = 0.2;
    private const double MaxZoom = 5.0;
    
    private readonly ToolManager _toolManager = new();
    
    private WriteableBitmap _currentBitmap;
    
    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        int width = (int)MainCanvas.ActualWidth;
        int height = (int)MainCanvas.ActualHeight;

        if (width == 0 || height == 0)
        {
            width = 800;
            height = 600;
        }

        _currentBitmap = new WriteableBitmap(width, height, 96, 96, PixelFormats.Pbgra32, null);
        MainBitmapImage.Source = _currentBitmap;
    }
    private void AnimateButton(Button btn, double scale)
    {
        if (btn.RenderTransform is ScaleTransform transform)
        {
            var duration = TimeSpan.FromMilliseconds(150);

            var animX = new DoubleAnimation
            {
                To = scale,
                Duration = duration,
            };

            var animY = new DoubleAnimation
            {
                To = scale,
                Duration = duration,
            };
            
            transform.BeginAnimation(ScaleTransform.ScaleXProperty, animX);
            transform.BeginAnimation(ScaleTransform.ScaleYProperty, animY);
        }
    }
    private void PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (!Keyboard.IsKeyDown(Key.LeftCtrl) && !Keyboard.IsKeyDown(Key.RightCtrl)) return;

        double zoom = CanvasScale.ScaleX;
        double oldZoom = zoom;
        
        zoom += e.Delta > 0 ? ZoomStep : -ZoomStep;
        zoom = Math.Max(MinZoom, Math.Min(MaxZoom, zoom));
        
        Point mousePos =  e.GetPosition(MainCanvas);

        CanvasScale.ScaleX = zoom;
        CanvasScale.ScaleY = zoom;

        double zoomProcentage = zoom * 20;
        ZoomBar.Value = zoomProcentage;
        ZoomLabel.Text = (zoomProcentage).ToString("F0") + "%";
        
        var sv = (ScrollViewer)sender;
        
        sv.ScrollToHorizontalOffset(
            (sv.HorizontalOffset + mousePos.X) * zoom / oldZoom - mousePos.X);
        sv.ScrollToVerticalOffset(
            (sv.VerticalOffset + mousePos.Y) * zoom / oldZoom - mousePos.Y);
        
        e.Handled = true;
    }

    private void BrushButton_Click(object sender, RoutedEventArgs e)
    {
        ToolOptionsPanel.Content = new BrushOptions();

        var brush = new Brush(MainCanvas, MainBitmapImage);
        brush.SubscribeOptions((BrushOptions)ToolOptionsPanel.Content);
        _toolManager.SetTool(brush);
    }

    private void FillButton_Click(object sender, RoutedEventArgs e)
    {
        ToolOptionsPanel.Content = new FillOptions();

        var fillTool = new FillTool(MainBitmapImage);
        fillTool.SubscribeOptions((FillOptions)ToolOptionsPanel.Content);
        _toolManager.SetTool(fillTool);
    }

    private void EraseButton_Click(object sender, RoutedEventArgs e)
    {
        ToolOptionsPanel.Content = new EraseOptions();

        var eraserTool = new EraserTool(MainCanvas, MainBitmapImage);
        eraserTool.SubscribeOptions((EraseOptions)ToolOptionsPanel.Content);
        _toolManager.SetTool(eraserTool);
    }

    private void ShapeButton_Click(object sender, RoutedEventArgs e)
    {
        ToolOptionsPanel.Content = new ShapeOptions();

        var shapeTool = new ShapeTool(MainCanvas, MainBitmapImage);
        shapeTool.SubscribeOptions((ShapeOptions)ToolOptionsPanel.Content);
        _toolManager.SetTool(shapeTool);
    }
    private void IncreaseObject(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn) AnimateButton(btn, 1.1);
    }

    private void DecreaseObject(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn) AnimateButton(btn, 1);
    }

    private void Canvas_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _toolManager.CurrentTool?.OnMouseDown(e.GetPosition(MainCanvas));
    }

    private void Canvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton == MouseButtonState.Pressed) 
            _toolManager.CurrentTool?.OnMouseMove(e.GetPosition(MainCanvas));
    }

    private void Canvas_MouseUp(object sender, MouseButtonEventArgs e)
    {
        _toolManager.CurrentTool?.OnMouseUp(e.GetPosition(MainCanvas));
    }
}