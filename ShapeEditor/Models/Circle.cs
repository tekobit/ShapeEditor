namespace ShapeEditor.Models;

public class Circle : Shape
{
    private double _horizontalSqueeze;
    private double _verticalSqueeze;

    public Circle()
    {
        _horizontalSqueeze = 1;
        _verticalSqueeze = 1;
    }

    public double HorizontalSqueeze
    {
        get => _horizontalSqueeze;
        set
        {
            if (_horizontalSqueeze != value)
            {
                _horizontalSqueeze = value;
                OnPropertyChanged();
            }
        }
    }

    public double VerticalSqueeze
    {
        get => _verticalSqueeze;
        set
        {
            if (_verticalSqueeze != value)
            {
                _verticalSqueeze = value;
                OnPropertyChanged();
            }
        }
    }
}