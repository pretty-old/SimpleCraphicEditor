using GraphicEditor.Tools;

namespace GraphicEditor;

public class ToolManager
{
    public ITool CurrentTool { get; private set; }

    public void SetTool(ITool tool)
    {
        CurrentTool?.Deactivate();
        CurrentTool = tool;
        CurrentTool?.Activate();
    }
}
