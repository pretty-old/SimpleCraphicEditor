using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using GraphicEditor.Tools;

namespace GraphicEditor.Options;

public partial class ShapeOptions : UserControl
{
    public event Action<ShapeType>? ShapeChanged;
    public event Action<Color>? StrokeColorChanged;
    public event Action<Color>? FillColorChanged;

    public ShapeOptions()
    {
        InitializeComponent();
        
        Application.Current.MainWindow.PreviewMouseDown += (s, e) =>
        {
            if (!StrokeColorPopup.IsMouseOver)
                StrokeColorPopup.IsOpen = false;

            if (!BrushColorPopup.IsMouseOver)
                BrushColorPopup.IsOpen = false;
        };
        
        ShapeComboBox.ItemsSource = Enum.GetValues(typeof(ShapeType));
        ShapeComboBox.SelectedIndex = 0;

        ShapeComboBox.SelectionChanged += (s, e) =>
        {
            if (ShapeComboBox.SelectedItem is ShapeType st)
                ShapeChanged?.Invoke(st);
        };
        
        BorderColorPicker.ColorChanged += c => 
        {
            StrokeColorChanged?.Invoke(c);
            CurrentStrokeColor.Background = new SolidColorBrush(c);
        };

        FillColorPicker.ColorChanged += c => 
        {
            FillColorChanged?.Invoke(c);
            CurrentFillColor.Background = new SolidColorBrush(c);
        };
    }

    private void CurrentStrokeColor_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (StrokeColorPopup.IsOpen) StrokeColorPopup.IsOpen = false;
        else StrokeColorPopup.IsOpen = true;
    }

    private void CurrentFillColor_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (BrushColorPopup.IsOpen) BrushColorPopup.IsOpen = false;
        else BrushColorPopup.IsOpen = true;
    }
}
