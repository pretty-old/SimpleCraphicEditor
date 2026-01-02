using System.Windows;

namespace GraphicEditor.Tools;

public interface ITool
{
    void OnMouseDown(Point p);
    void OnMouseMove(Point p);
    void OnMouseUp(Point p);

    void Activate();
    void Deactivate();
}
