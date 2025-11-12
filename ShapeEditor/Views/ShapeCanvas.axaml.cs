using System;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using ShapeEditor.Models;
using Rectangle = ShapeEditor.Models.Rectangle;
using Shape = ShapeEditor.Models.Shape;

namespace ShapeEditor.Views;

public partial class ShapeCanvas : Control
{
    private Shape? _previousShape;
    
    static ShapeCanvas()
    {
        AffectsRender<ShapeCanvas>(ShapeProperty);
    }
    
    public static readonly StyledProperty<Shape?> ShapeProperty =
        AvaloniaProperty.Register<ShapeCanvas, Shape?>(nameof(Shape));        

    public Shape? Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        
        if (change.Property == ShapeProperty)
        {
            if (_previousShape is INotifyPropertyChanged oldShape)
            {
                oldShape.PropertyChanged -= OnShapePropertyChanged;
            }
            
            if (change.NewValue is INotifyPropertyChanged newShape)
            {
                newShape.PropertyChanged += OnShapePropertyChanged;
                _previousShape = (Shape)change.NewValue;
            }
        }
    }

    private void OnShapePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        InvalidateVisual();
    }

    public override void Render(DrawingContext drawingContext)
    {
        base.Render(drawingContext);

        switch (Shape)
        {
            case null:
                return;
            case Rectangle rectangle:
                DrawRectangle(drawingContext, rectangle);
                break;
            case Circle circle:
                DrawCircle(drawingContext, circle);
                break;
        }
    }

    private void DrawRectangle(DrawingContext drawingContext, Rectangle rectangle)
    {
        var brush = new SolidColorBrush(rectangle.Color);
        var pen = new Pen(Brushes.Black);

        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);
        var canvasRectangle = new Rect(
            -rectangle.Width / 2,
            -rectangle.Height / 2,
            rectangle.Width,
            rectangle.Height);

        var radians = rectangle.RotationAngle * Math.PI / 180;
        var transform = Matrix.CreateRotation(radians)*Matrix.CreateTranslation(center);

        using (drawingContext.PushTransform(transform))
        {
            drawingContext.DrawRectangle(brush, pen, canvasRectangle);
        }

    }

    private void DrawCircle(DrawingContext drawingContext, Circle circle)
    {
        throw new NotImplementedException();
    }
}