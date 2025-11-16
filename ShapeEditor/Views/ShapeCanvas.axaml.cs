using System;
using System.ComponentModel;
using System.Globalization;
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

    public Shape? Shape
    {
        get => GetValue(ShapeProperty);
        set => SetValue(ShapeProperty, value);
    }
    
    public double CanvasActualWidth
    {
        get => GetValue(CanvasActualWidthProperty);
        private set => SetValue(CanvasActualWidthProperty, value);
    }
    public double CanvasActualHeight
    {
        get => GetValue(CanvasActualHeightProperty);
        private set => SetValue(CanvasActualHeightProperty, value);
    }

    static ShapeCanvas()
    {
        AffectsRender<ShapeCanvas>(ShapeProperty);
    }

    public static readonly StyledProperty<Shape?> ShapeProperty =
        AvaloniaProperty.Register<ShapeCanvas, Shape?>(nameof(Shape));
    
    public static readonly StyledProperty<double> CanvasActualWidthProperty =
        AvaloniaProperty.Register<ShapeCanvas,double>(nameof(CanvasActualWidth));
    
    public static readonly StyledProperty<double> CanvasActualHeightProperty =
        AvaloniaProperty.Register<ShapeCanvas, double>(nameof(CanvasActualHeight));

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
    
    protected override Size ArrangeOverride(Size finalSize)
    {
        var arrangedSize = base.ArrangeOverride(finalSize);

        CanvasActualHeight = arrangedSize.Height;
        CanvasActualWidth = arrangedSize.Width;

        return arrangedSize;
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
            DrawText(drawingContext, rectangle, rectangle.Width, rectangle.Height);
        }

    }

    private void DrawCircle(DrawingContext drawingContext, Circle circle)
    {
        var brush = new SolidColorBrush(circle.Color);
        var pen = new Pen(Brushes.Black);
        
        var center = new Point(Bounds.Width / 2, Bounds.Height / 2);

        var baseRadius = Math.Min(Bounds.Width, Bounds.Height) * 0.45;
        
        var radiusX = baseRadius* circle.HorizontalSqueeze;
        var radiusY = baseRadius*circle.VerticalSqueeze;
        
        var transform = Matrix.CreateTranslation(center);
        
        using (drawingContext.PushTransform(transform))
        {
            drawingContext.DrawEllipse(
                brush,
                pen,
                new Point(0,0),
                radiusX,
                radiusY);
            DrawText(drawingContext, circle, radiusX, radiusY);
        }
    }

    private void DrawText(DrawingContext drawingContext, Shape shape, double maxWidth, double maxHeight)
    {
        if (string.IsNullOrEmpty(shape.Text)) return;
        
        var fontsize = CalculateFontSize(shape.Text, maxWidth, maxHeight);

        if (fontsize<1) return;
        
        

        var formatted = new FormattedText(
            shape.Text,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Arial"),
            fontsize,
            new SolidColorBrush(shape.TextColor));
        
        var center = new  Point(- formatted.Width/2, - formatted.Height/2);
        
        drawingContext.DrawText(formatted, center);
    }

    private double CalculateFontSize(string shapeText, double maxWidth, double maxHeight)
    {
        const double initialFontsize = 100;
        const double padding = 0.8;
        
        var formatted = new FormattedText(
            shapeText,
            CultureInfo.CurrentCulture,
            FlowDirection.LeftToRight,
            new Typeface("Arial"),
            initialFontsize,
            Brushes.Black);
        
        double textWidth = formatted.Width;
        double textHeight = formatted.Height;
        
        double widthScale = maxWidth / textWidth;
        double heightScale = maxHeight / textHeight;
        
        double scale = Math.Min(widthScale, heightScale);
        
        return initialFontsize * scale * padding;
    }
}