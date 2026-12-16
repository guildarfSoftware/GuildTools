using Avalonia.Controls;
using Avalonia.Interactivity;

namespace GuildTools.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnSelectToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("select");
    }

    private void OnRoomToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("room");
    }

    private void OnFreeWallToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("freewall");
    }

    private void OnEraserToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("eraser");
    }
}