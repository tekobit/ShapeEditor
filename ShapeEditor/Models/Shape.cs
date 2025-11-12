using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Media;

namespace ShapeEditor.Models;

public abstract class Shape : INotifyPropertyChanged
{
    private Color _color;
    private string _text;
    private Color _textColor;

    protected Shape()
    {
        _color = Colors.White;
        _text = "text";
        _textColor = Colors.Black;
    }

    public Color Color
    {
        get => _color;
        set
        {
            if (_color != value)
            {
                _color = value;
                OnPropertyChanged();
            }
        }
    }

    public string Text
    {
        get => _text;
        set
        {
            if (_text != value)
            {
                _text = value;
                OnPropertyChanged();
            }
        }
    }

    public Color TextColor
    {
        get => _textColor;
        set
        {
            if (_textColor != value)
            {
                _textColor = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}