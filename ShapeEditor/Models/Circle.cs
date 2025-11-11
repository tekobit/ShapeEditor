namespace ShapeEditor.Models;

public class Circle : Shape
{
    public Circle()
    {
        HorizontalSqueeze = 1;
        VerticalSqueeze = 1;
    }

    public double HorizontalSqueeze { get; set; }

    public double VerticalSqueeze { get; set; }
}