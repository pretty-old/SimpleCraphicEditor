using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace GraphicEditor.Options;

public partial class FillOptions : UserControl
{
    public event Action<Color> ColorChanged;
    public FillOptions()
    {
        InitializeComponent();
        
        Application.Current.MainWindow.PreviewMouseDown += (s, e) =>
        {
            if (!BrushColorPopup.IsMouseOver)
                BrushColorPopup.IsOpen = false;
        };


        BrushColorPicker.ColorChanged += BrushColorChanged;
    }

    private void CurrentColor_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (BrushColorPopup.IsOpen) BrushColorPopup.IsOpen = false;
        else BrushColorPopup.IsOpen = true;
    }

    private void BrushColorChanged(Color color)
    {
        ColorChanged?.Invoke(color);
        
        CurrentColor.Background = new SolidColorBrush(color);
    }
}