using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ShapeEditor.Models;

namespace ShapeEditor.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Rectangle _rectangle = new ();
    
    private readonly Circle _circle = new ();
    
    private const double MinRectangleSideSize = 10.0;
    private const double MinCircleSqueeze = 0.1;
    
    [ObservableProperty]
    private Shape _currentShape;
    
    [ObservableProperty]
    private double _maxRectangleWidth = 500.0;
    
    [ObservableProperty]
    private double _maxRectangleHeight = 500.0;
    
    [ObservableProperty]
    private double _maxHorizontalSqueeze = 3.0; 

    [ObservableProperty]
    private double _maxVerticalSqueeze = 3.0;
    
    [ObservableProperty]
    private double _canvasWidth;
    
    [ObservableProperty]
    private double _canvasHeight;
    
    public MainWindowViewModel()
    {
        _currentShape = _rectangle;
    }


    partial void OnCurrentShapeChanged(Shape value)
    {
        OnPropertyChanged(nameof(IsRectangleSelected));
        OnPropertyChanged(nameof(IsCircleSelected));
        
        OnPropertyChanged(nameof(FigureColor));
        OnPropertyChanged(nameof(FigureText));
        OnPropertyChanged(nameof(FigureTextColor));
    }
    
    partial void OnCanvasWidthChanged(double value)
    {
        MaxRectangleWidth = value;

        if (RectangleWidth > value)
        {
            RectangleWidth = value;
        }
        
        UpdateSqueezeLimits();
    }
    partial void OnCanvasHeightChanged(double value)
    {
        MaxRectangleHeight = value;

        if (RectangleHeight > value)
        {
            RectangleHeight = value;
        }
        
        UpdateSqueezeLimits();
    }

    private void UpdateSqueezeLimits()
    {
        double baseRadius = Math.Min(CanvasWidth, CanvasHeight) * 0.45;
            
        if (baseRadius > 0)
        {
            MaxHorizontalSqueeze = CanvasWidth / (baseRadius * 2);
            MaxVerticalSqueeze = CanvasHeight / (baseRadius * 2);
        }

        if (CircleHorizontalSqueeze > MaxHorizontalSqueeze)
        {
            CircleHorizontalSqueeze = MaxHorizontalSqueeze;
        }

        if (CircleVerticalSqueeze > MaxVerticalSqueeze)
        {
            CircleVerticalSqueeze = MaxVerticalSqueeze;
        }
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
                CurrentShape = _circle;
            }
        }
    }
    
    //shape fields
    public Color FigureColor
    {
        get => CurrentShape.Color;
        set => SetProperty(CurrentShape.Color, value,CurrentShape, (shape, val) => shape.Color = val );
    }

    public string FigureText
    {
        get => CurrentShape.Text;
        set => SetProperty(CurrentShape.Text, value ?? string.Empty,CurrentShape, (shape, val) => shape.Text = val );
    }

    public Color FigureTextColor
    {
        get => CurrentShape.TextColor;

        set => SetProperty(CurrentShape.TextColor, value,CurrentShape, (shape, val) => shape.TextColor = val );
    }
    
    // rectangle fields

    public double RectangleWidth
    {
        get => _rectangle.Width;
        set => SetProperty(_rectangle.Width, Math.Clamp(value,MinRectangleSideSize,MaxRectangleWidth), _rectangle, (rect, val) => rect.Width = val );
    }
    
    public double RectangleHeight
    {
        get => _rectangle.Height;
        set => SetProperty(_rectangle.Height, Math.Clamp(value,MinRectangleSideSize,MaxRectangleHeight), _rectangle, (rect, val) => rect.Height = val );
    }
    
    public double RectangleRotationAngle
    {
        get => _rectangle.RotationAngle;
        set => SetProperty(_rectangle.RotationAngle, value, _rectangle, (rect, val) => rect.RotationAngle = val );
    }
    
    // circle fields
    public double CircleHorizontalSqueeze
    {
        get => _circle.HorizontalSqueeze;
        set => SetProperty(_circle.HorizontalSqueeze, Math.Clamp(value,MinCircleSqueeze,MaxHorizontalSqueeze), _circle, (circle, val) => circle.HorizontalSqueeze = val );
    }

    public double CircleVerticalSqueeze
    {
        get => _circle.VerticalSqueeze;
        set => SetProperty(_circle.VerticalSqueeze, Math.Clamp(value,MinCircleSqueeze,MaxVerticalSqueeze), _circle, (circle, val) => circle.VerticalSqueeze = val );
    }
}