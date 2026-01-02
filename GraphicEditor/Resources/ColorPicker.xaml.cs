using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace GraphicEditor.Resources;

public partial class ColorPicker : UserControl
{
    private double _hue = 0;
    private double _saturation = 0;
    private double _value = 1;
    
    public event Action<Color> ColorChanged;
    public ColorPicker()
    {
        InitializeComponent();
        
        GenerateHueBitmap();
        GenerateSVBitmap();
    }
    private void SV_MouseDown(object sender, MouseButtonEventArgs e)
    {
        var p = e.GetPosition(SVCanvas);

        double x = Math.Clamp(p.X, 0, SVCanvas.ActualWidth);
        double y = Math.Clamp(p.Y, 0, SVCanvas.ActualHeight);

        _saturation = x / SVCanvas.ActualWidth;
        _value = 1 - y / SVCanvas.ActualHeight;
        
        ColorChanged?.Invoke(
            HsvToRgb(_hue, _saturation, _value)
        );
    }

    private void SV_MouseMove(object sender, MouseEventArgs e)
    {
        double y = e.GetPosition(SVCanvas).Y;
        double x = e.GetPosition(SVCanvas).X;
        
        double selectorHeight = SVSelector.Height;
        double selectorWidth = SVSelector.Width;
        double h = SVCanvas.ActualHeight;
        double w = SVCanvas.ActualWidth;
        
        double top = y - selectorHeight / 2;
        double left = x - selectorWidth / 2;
        
        if (top < 0)
            top = 0;
        
        double maxTop = h - selectorHeight;
        if (top > maxTop)
            top = maxTop;
        
        if (left < 0)
            left = 0;
        
        double maxLeft = w - selectorWidth;
        if(left > maxLeft) 
            left = maxLeft;
        
        Canvas.SetTop(SVSelector, top);
        Canvas.SetLeft(SVSelector, left);
    }

    private void Hue_MouseDown(object sender, MouseButtonEventArgs e)
    {
        double y = e.GetPosition(HueCanvas).Y;
        double height = HueCanvas.ActualHeight;

        _hue = 360.0 * y / height;
        _hue = Math.Clamp(_hue, 0, 360);
        GenerateSVBitmap();
    }


    private void Hue_MouseMove(object sender, MouseEventArgs e)
    {
        double y = e.GetPosition(HueCanvas).Y;
        double h = HueCanvas.ActualHeight;
        double selH = HueSelector.Height;
        
        double top = y - selH / 2;
        
        if (top < 0)
            top = 0;
        
        double maxTop = h - selH;
        if (top > maxTop)
            top = maxTop;
        
        Canvas.SetTop(HueSelector, top);
    }
    
    private void GenerateHueBitmap()
    {
        int h = 150;
        int w = 20;
        
        var bmp = new WriteableBitmap(w,h,96,96,PixelFormats.Bgr32, null);
        var pixels = new byte[w* h * 4];

        for (int y = 0; y < h; y++)
        {
            double hue = 360.0 * y / (h - 1);
            Color c = HsvToRgb(hue, 1, 1);
            
            for (int x = 0; x < w; x++)
            {
                int i = (y * w + x) * 4; 
                pixels[i + 0] = c.B;
                pixels[i + 1] = c.G;
                pixels[i + 2] = c.R;
                pixels[i + 3] = 255;
            }
        }

        bmp.WritePixels(new Int32Rect(0,0,w,h), pixels, w*4, 0);
        HueImage.Source = bmp;
    }

    private void GenerateSVBitmap()
    {
        int w = 180;
        int h = 150;
        
        var bmp = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgr32, null);
        var pixels = new byte[w * h * 4];

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                double s = (double)x / (w - 1);
                double v = 1.0 - (double)y / (h - 1);

                Color c = HsvToRgb(_hue, s, v);
                int i = (y * w + x) * 4;
                
                pixels[i + 0] = c.B;
                pixels[i + 1] = c.G;
                pixels[i + 2] = c.R;
                pixels[i + 3] = 255;
            }
        }
        
        bmp.WritePixels(new Int32Rect(0, 0, w, h), pixels, w * 4, 0);
        SVImage.Source = bmp;
    }
    
    private Color HsvToRgb(double hue, double saturation, double value)
    {
        int hi = (int)(hue / 60) % 6;
        double f = hue / 60 - Math.Floor(hue / 60);

        value *= 255;
        byte p = (byte)(value * (1 - saturation));
        byte q = (byte)(value * (1 - f * saturation));
        byte t = (byte)(value * (1 - (1 - f) * saturation));
        byte vb = (byte)value;

        return hi switch
        {
            0 => Color.FromRgb(vb,t,p),
            1 => Color.FromRgb(q,vb,p),
            2 => Color.FromRgb(p,vb,t),
            3 => Color.FromRgb(p,q,vb),
            4 => Color.FromRgb(t,p,vb),
            _ => Color.FromRgb(vb,p,q),
        };
    }
    
}