namespace ShapeEditor.Models;

public class Rectangle : Shape
{
    public Rectangle()
    {
        Width = 200;
        Height = 100;
        RotationAngle = 0;
    }

    public double Width { get; set; }
    
    public double Height { get; set; }
    
    public double RotationAngle { get; set; }
}