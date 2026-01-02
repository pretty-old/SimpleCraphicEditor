using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using GraphicEditor.Options;

namespace GraphicEditor.Tools
{
public class FillTool : ITool
    {
        private readonly Image _image;
        private WriteableBitmap _bitmap;
        private Color _fillColor = Colors.White;

        public FillTool(Image image)
        {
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
                pixels[i + 0] = 255; 
                pixels[i + 1] = 255; 
                pixels[i + 2] = 255; 
                pixels[i + 3] = 255; 
            }
            bmp.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
            return bmp;
        }

        public void Activate() { }
        public void Deactivate() { }
        public void OnMouseMove(Point p) { }
        public void OnMouseUp(Point p) { }

        public void OnMouseDown(Point p)
        {
            FillBitmap(_fillColor);
        }

        private void FillBitmap(Color color)
        {
            int width = _bitmap.PixelWidth;
            int height = _bitmap.PixelHeight;
            byte[] pixels = new byte[width * height * 4];

            for (int i = 0; i < pixels.Length; i += 4)
            {
                pixels[i + 0] = color.B;
                pixels[i + 1] = color.G;
                pixels[i + 2] = color.R;
                pixels[i + 3] = 255;
            }

            _bitmap.WritePixels(new Int32Rect(0, 0, width, height), pixels, width * 4, 0);
        }

        public void SubscribeOptions(FillOptions options)
        {
            options.ColorChanged += c => _fillColor = c;
        }
    }
}
