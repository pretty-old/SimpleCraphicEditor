using System.Windows;
using System.Windows.Controls;

namespace GraphicEditor.Options;

public partial class EraseOptions : UserControl
{
    public Action<int> SizeChanged;
    
    public EraseOptions()
    {
        InitializeComponent();
    }

    private void SliderValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        SizeChanged?.Invoke((int)e.NewValue);
    }
}