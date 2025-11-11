using Avalonia.Markup.Xaml.MarkupExtensions;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ShapeEditor.Models;

namespace ShapeEditor.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Rectangle _rectangle = new Rectangle();
    
    private readonly Circle _circle = new Circle();
    
    [ObservableProperty]
    private Shape _currentShape;

    public MainWindowViewModel()
    {
        _currentShape = _rectangle;
    }

    
    // for selection buttons
    public bool IsRectangleSelected
    {
        get => CurrentShape is Rectangle;

        set
        {
            if (value && CurrentShape is not Rectangle)
            {
                CurrentShape = _rectangle;
                
                OnPropertyChanged(nameof(IsRectangleSelected));
                OnPropertyChanged(nameof(IsCircleSelected));
                
                OnPropertyChanged(nameof(FigureColor));
                OnPropertyChanged(nameof(FigureText));
                OnPropertyChanged(nameof(FigureTextColor));
            }
        }
    }
    
    public bool IsCircleSelected
    {
        get => CurrentShape is Circle;

        set
        {
            if (value && CurrentShape is not Circle)
            {
                CurrentShape = _rectangle;
                
                OnPropertyChanged(nameof(IsRectangleSelected));
                OnPropertyChanged(nameof(IsCircleSelected));
                
                OnPropertyChanged(nameof(FigureColor));
                OnPropertyChanged(nameof(FigureText));
                OnPropertyChanged(nameof(FigureTextColor));
            }
        }
    }
    
    //shape fields
    public Color FigureColor
    {
        get => CurrentShape.Color;
        set
        {
            if (CurrentShape.Color != value)
            {
                CurrentShape.Color = value;
                OnPropertyChanged(nameof(FigureColor));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }

    public string FigureText
    {
        get => CurrentShape.Text;
        set
        {
            if (CurrentShape.Text != value)
            {
                CurrentShape.Text = value;
                OnPropertyChanged(nameof(FigureText));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }

    public Color FigureTextColor
    {
        get => CurrentShape.TextColor;

        set
        {
            if (CurrentShape.TextColor != value)
            {
                CurrentShape.TextColor = value;
                OnPropertyChanged(nameof(FigureTextColor));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }
    
    // rectangle fields

    public double RectangleWidth
    {
        get => _rectangle.Width;
        set
        {
            if (_rectangle.Width != value)
            {
                _rectangle.Width = value;
                OnPropertyChanged(nameof(RectangleWidth));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }
    
    public double RectangleHeight
    {
        get => _rectangle.Height;
        set
        {
            if (_rectangle.Height != value)
            {
                _rectangle.Height = value;
                OnPropertyChanged(nameof(RectangleHeight));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }
    public double RectangleRotationAngle
    {
        get => _rectangle.RotationAngle;
        set
        {
            if (_rectangle.RotationAngle != value)
            {
                _rectangle.RotationAngle = value;
                OnPropertyChanged(nameof(RectangleRotationAngle));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }
    
    // circle fields
    public double CircleHorizontalSqueeze
    {
        get => _circle.HorizontalSqueeze;
        set
        {
            if (_circle.HorizontalSqueeze != value)
            {
                _circle.HorizontalSqueeze = value;
                OnPropertyChanged(nameof(CircleHorizontalSqueeze));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }

    public double CircleVerticalSqueeze
    {
        get => _circle.VerticalSqueeze;
        set
        {
            if (_circle.VerticalSqueeze != value)
            {
                _circle.VerticalSqueeze = value;
                OnPropertyChanged(nameof(CircleVerticalSqueeze));
                OnPropertyChanged(nameof(CurrentShape));
            }
        }
    }
}