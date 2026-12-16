using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace GuildTools.Core.Models;

public enum LayerType
{
    Background,
    Rooms,
    FreeWalls,
    Entities,
    Overlays
}

public sealed class Layer : INotifyPropertyChanged
{
    public LayerType Type { get; init; }

    private bool isVisible = true;
    public bool IsVisible
    {
        get => isVisible;
        set
        {
            if (isVisible == value)
                return;
            isVisible = value;
            OnPropertyChanged();
        }
    }

    private bool isLocked;
    public bool IsLocked
    {
        get => isLocked;
        set
        {
            if (isLocked == value)
                return;
            isLocked = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
