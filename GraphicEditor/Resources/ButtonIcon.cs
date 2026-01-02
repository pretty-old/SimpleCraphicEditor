using System.Windows;
using System.Windows.Media;

namespace GraphicEditor.Resources;

public static class ButtonIcon
{
    public static ImageSource GetIcon(DependencyObject obj)
        => (ImageSource)obj.GetValue(IconProperty);

    public static void SetIcon(DependencyObject obj, ImageSource value)
        => obj.SetValue(IconProperty, value);

    public static readonly DependencyProperty IconProperty =
        DependencyProperty.RegisterAttached(
            "Icon",
            typeof(ImageSource),
            typeof(ButtonIcon),
            new PropertyMetadata(null));
}
