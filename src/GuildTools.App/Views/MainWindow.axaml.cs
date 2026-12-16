using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using GuildTools.App.ViewModels;
using GuildTools.Core.Services;
using GuildTools.Rendering;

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

    private async void OnExportPngClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Export map as PNG",
            SuggestedFileName = "map.png",
            DefaultExtension = "png",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("PNG image")
                {
                    Patterns = ["*.png"]
                }
            }
        });

        if (file == null)
            return;

        await using var stream = await file.OpenWriteAsync();
        await stream.DisposeAsync();

        new PngExporter().Export(viewModel.Map, new MapExportOptions(), file.Path.LocalPath);
    }

    private void OnEntityToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("entity");
    }

    private void OnEraserToolClick(object? sender, RoutedEventArgs e)
    {
        MapCanvas.ActivateTool("eraser");
    }
}