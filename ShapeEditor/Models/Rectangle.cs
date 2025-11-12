namespace ShapeEditor.Models;

public class Rectangle : Shape
{
    private double _width;
    private double _height;
    private double _rotationAngle;

    public Rectangle()
    {
        _width = 200;
        _height = 100;
        _rotationAngle = 0;
    }

    public double Width
    {
        get => _width;
        set
        {
            if (_width != value)
            {
                _width = value;
                OnPropertyChanged();
            }
        }
    }
    
    public double Height
    {
        get => _height;
        set
        {
            if (_height != value)
            {
                _height = value;
                OnPropertyChanged();
            }
        }
    }
    
    public double RotationAngle
    {
        get => _rotationAngle;
        set
        {
            if (_rotationAngle != value)
            {
                _rotationAngle = value;
                OnPropertyChanged();
            }
        }
    }
}