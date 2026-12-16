using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GuildTools.Core.Models;

public sealed class GridSettings : INotifyPropertyChanged
{
    private bool isEnabled;
    public bool IsEnabled
    {
        get => isEnabled;
        set { if (isEnabled != value) { isEnabled = value; OnPropertyChanged(); } }
    }

    private bool snappingEnabled;
    public bool SnappingEnabled
    {
        get => snappingEnabled;
        set { if (snappingEnabled != value) { snappingEnabled = value; OnPropertyChanged(); } }
    }

    private double cellSizeFeet = 5.0;
    public double CellSizeFeet
    {
        get => cellSizeFeet;
        set { if (cellSizeFeet != value) { cellSizeFeet = value; OnPropertyChanged(); } }
    }

    private double pixelsPerFoot = 20.0;
    public double PixelsPerFoot
    {
        get => pixelsPerFoot;
        set { if (pixelsPerFoot != value) { pixelsPerFoot = value; OnPropertyChanged(); } }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
