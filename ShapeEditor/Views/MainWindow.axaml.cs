using Avalonia.Controls;
using ShapeEditor.ViewModels;

namespace ShapeEditor.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new MainWindowViewModel();
    }
}