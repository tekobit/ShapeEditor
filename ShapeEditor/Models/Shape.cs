using Avalonia.Media;

namespace ShapeEditor.Models;

public abstract class Shape
{
    protected Shape()
    {
        Color = Colors.Black;
        Text = "text";
        TextColor = Colors.Black;
    }

    public Color Color { get; set; }
    
    public string Text { get; set; }
    
    public Color TextColor { get; set; }
}