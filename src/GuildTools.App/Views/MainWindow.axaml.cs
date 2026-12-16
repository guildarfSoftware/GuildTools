using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Threading.Tasks;
using System.Linq;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using GuildTools.App.ViewModels;
using GuildTools.Core.Services;

namespace GuildTools.App.Views;

public partial class MainWindow : Window
{
    private bool allowClose;

    public MainWindow()
    {
        InitializeComponent();
        Closing += OnClosing;
    }

    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (allowClose)
            return;

        if (DataContext is not MainViewModel viewModel || !viewModel.IsDirty)
            return;

        e.Cancel = true;
        var result = await new UnsavedChangesDialog().ShowDialog<UnsavedChangesResult>(this);

        if (result == UnsavedChangesResult.Cancel)
            return;

        if (result == UnsavedChangesResult.Discard)
        {
            allowClose = true;
            Close();
            return;
        }

        if (string.IsNullOrWhiteSpace(viewModel.CurrentFilePath))
        {
            if (!await SaveAsAsync(viewModel))
                return;
        }
        else
        {
            await new MapFileService().SaveAsync(viewModel.Map, viewModel.CurrentFilePath);
            viewModel.MarkSaved(viewModel.CurrentFilePath);
        }

        allowClose = true;
        Close();
    }

    protected override async void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.N)
        {
            OnNewClick(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.O)
        {
            OnOpenClick(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) &&
                 e.KeyModifiers.HasFlag(KeyModifiers.Shift) && e.Key == Key.S)
        {
            OnSaveAsClick(this, new RoutedEventArgs());
            e.Handled = true;
        }
        else if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Key == Key.S)
        {
            OnSaveClick(this, new RoutedEventArgs());
            e.Handled = true;
        }
    }

    private async void OnNewClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
            viewModel.NewMap();
    }

    private async void OnOpenClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open map",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("GuildTools map") { Patterns = ["*.json"] }
            }
        });

        var file = files.FirstOrDefault();
        if (file == null)
            return;

        var mapFileService = new MapFileService();
        var map = await mapFileService.LoadAsync(file.Path.LocalPath);
        viewModel.ReplaceMap(map, file.Path.LocalPath);
    }

    private async void OnSaveClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainViewModel viewModel)
            return;

        if (string.IsNullOrWhiteSpace(viewModel.CurrentFilePath))
        {
            await SaveAsAsync(viewModel);
            return;
        }

        await new MapFileService().SaveAsync(viewModel.Map, viewModel.CurrentFilePath);
        viewModel.MarkSaved(viewModel.CurrentFilePath);
    }

    private async void OnSaveAsClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is MainViewModel viewModel)
            await SaveAsAsync(viewModel);
    }

    private async Task<bool> SaveAsAsync(MainViewModel viewModel)
    {
        var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save map",
            SuggestedFileName = "map.json",
            DefaultExtension = "json",
            FileTypeChoices = new[]
            {
                new FilePickerFileType("GuildTools map") { Patterns = ["*.json"] }
            }
        });

        if (file == null)
            return false;

        await new MapFileService().SaveAsync(viewModel.Map, file.Path.LocalPath);
        viewModel.MarkSaved(file.Path.LocalPath);
        return true;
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