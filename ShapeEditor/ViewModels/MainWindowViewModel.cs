using System;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using ShapeEditor.Models;

namespace ShapeEditor.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly Rectangle _rectangle = new ();
    
    private readonly Circle _circle = new ();
    
    [ObservableProperty]
    private Shape _currentShape;
    
    [ObservableProperty]
    private double _maxRectangleWidth;
    
    [ObservableProperty]
    private double _maxRectangleHeight;
    
    [ObservableProperty]
    private double _maxHorizontalSqueeze = 3.0; // Значение по умолчанию

    [ObservableProperty]
    private double _maxVerticalSqueeze = 3.0;
    
    public MainWindowViewModel()
    {
        _currentShape = _rectangle;
        
        _rectangle.PropertyChanged += OnShapePropertyChanged;
        _circle.PropertyChanged += OnShapePropertyChanged;
    }

    private void OnShapePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (sender == CurrentShape)
        {
            switch (e.PropertyName)
            {
                case nameof(Shape.Color):
                    OnPropertyChanged(nameof(FigureColor));
                    break;
                case nameof(Shape.Text):
                    OnPropertyChanged(nameof(FigureText));
                    break;
                case nameof(Shape.TextColor):
                    OnPropertyChanged(nameof(FigureTextColor));
                    break;
            }
        }
        if (sender == _rectangle && CurrentShape is Rectangle)
        {
            switch (e.PropertyName)
            {
                case nameof(Rectangle.Width):
                    OnPropertyChanged(nameof(RectangleWidth));
                    break;
                case nameof(Rectangle.Height):
                    OnPropertyChanged(nameof(RectangleHeight));
                    break;
                case nameof(Rectangle.RotationAngle):
                    OnPropertyChanged(nameof(RectangleRotationAngle));
                    break;
            }
        }
        else if (sender == _circle && CurrentShape is Circle)
        {
            switch (e.PropertyName)
            {
                case nameof(Circle.HorizontalSqueeze):
                    OnPropertyChanged(nameof(CircleHorizontalSqueeze));
                    break;
                case nameof(Circle.VerticalSqueeze):
                    OnPropertyChanged(nameof(CircleVerticalSqueeze));
                    break;
            }
        }
    }

    partial void OnCurrentShapeChanged(Shape value)
    {
        OnPropertyChanged(nameof(IsRectangleSelected));
        OnPropertyChanged(nameof(IsCircleSelected));
        
        OnPropertyChanged(nameof(FigureColor));
        OnPropertyChanged(nameof(FigureText));
        OnPropertyChanged(nameof(FigureTextColor));
        
        OnPropertyChanged(nameof(RectangleWidth));
        OnPropertyChanged(nameof(RectangleHeight));
        OnPropertyChanged(nameof(RectangleRotationAngle));
        
        OnPropertyChanged(nameof(CircleHorizontalSqueeze));
        OnPropertyChanged(nameof(CircleVerticalSqueeze));
    }

    partial void OnMaxRectangleWidthChanged(double value)
    {
        if (RectangleWidth > value)
        {
            RectangleWidth = value;
        }
    }

    partial void OnMaxRectangleHeightChanged(double value)
    {
        if (RectangleHeight > value)
        {
            RectangleHeight = value;
        }
    }
    partial void OnMaxHorizontalSqueezeChanged(double value)
    {
        if (CircleHorizontalSqueeze > value)
        {
            CircleHorizontalSqueeze = value;
        }
    }

    partial void OnMaxVerticalSqueezeChanged(double value)
    {
        if (CircleVerticalSqueeze > value)
        {
            CircleVerticalSqueeze = value;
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
        set
        {
            if (CurrentShape.Color != value)
            {
                CurrentShape.Color = value;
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
            }
        }
    }
}