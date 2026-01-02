using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using GraphicEditor.Resources;

namespace GraphicEditor.Options;

public partial class BrushOptions : UserControl
{
    public event Action<Color>? ColorChanged;
    public event Action<double>? SizeChanged;
    
    private bool _isPopupDragging = false;
    private Point _popupDragStartPoint;
    public BrushOptions()
    {
        InitializeComponent();
        
        Application.Current.MainWindow.PreviewMouseDown += (s, e) =>
        {
            if (!BrushColorPopup.IsMouseOver)
                BrushColorPopup.IsOpen = false;
        };


        BrushColorPicker.ColorChanged += BrushColorPicker_ColorChanged;
    }

    private void CurrentColor_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (BrushColorPopup.IsOpen) BrushColorPopup.IsOpen = false;
        else BrushColorPopup.IsOpen = true;
    }

    private void BrushColorPicker_ColorChanged(Color color)
    {
        ColorChanged?.Invoke(color);
        
        CurrentColor.Background = new SolidColorBrush(color);
    }

    private void SliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        SizeChanged?.Invoke(e.NewValue);
    }
}