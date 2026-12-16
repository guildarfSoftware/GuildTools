using System.Globalization;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GuildTools.Core.Models;
using GuildTools.Core.Services;

namespace GuildTools.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ILocalizationService _localization;

    public MainViewModel(ILocalizationService localization)
    {
        _localization = localization;
        _localization.CurrentCultureChanged += (_, _) => OnPropertyChanged(nameof(WelcomeText));
    }

    public string WelcomeText => _localization.GetString("Welcome");

    public IReadOnlyList<CultureInfo> SupportedCultures => _localization.SupportedCultures;

    public CultureInfo CurrentCulture
    {
        get => _localization.CurrentCulture;
        set => _localization.CurrentCulture = value;
    }

    private Map map = CreateDemoMap();
    public Map Map
    {
        get => map;
        private set => SetProperty(ref map, value);
    }

    public string? CurrentFilePath { get; private set; }

    private bool isDirty;
    public bool IsDirty
    {
        get => isDirty;
        private set => SetProperty(ref isDirty, value);
    }

    public void NewMap()
    {
        Map = new Map
        {
            Name = "Untitled Map",
            Grid = new GridSettings
            {
                IsEnabled = true,
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };
        CurrentFilePath = null;
        OnPropertyChanged(nameof(CurrentFilePath));
        IsDirty = true;
    }

    public void ReplaceMap(Map map, string? filePath)
    {
        Map = map;
        CurrentFilePath = filePath;
        OnPropertyChanged(nameof(CurrentFilePath));
        IsDirty = false;
    }

    private Room? selectedRoom;
    public Room? SelectedRoom
    {
        get => selectedRoom;
        private set
        {
            if (SetProperty(ref selectedRoom, value))
                OnPropertyChanged(nameof(SelectedRoomName));
        }
    }

    private Entity? selectedEntity;
    public Entity? SelectedEntity
    {
        get => selectedEntity;
        private set => SetProperty(ref selectedEntity, value);
    }

    public string SelectedRoomName => selectedRoom?.Name ?? string.Empty;

    public void SelectRoom(Room? room)
    {
        SelectedRoom = room;
        SelectedEntity = null;
    }

    public void SelectEntity(Entity? entity)
    {
        SelectedEntity = entity;
        SelectedRoom = null;
    }

    public void ClearSelection()
    {
        SelectedRoom = null;
        SelectedEntity = null;
    }

    public void MarkDirty()
    {
        IsDirty = true;
    }

    public void MarkSaved(string filePath)
    {
        CurrentFilePath = filePath;
        OnPropertyChanged(nameof(CurrentFilePath));
        IsDirty = false;
    }

    private static Map CreateDemoMap()
    {
        var map = new Map
        {
            Name = "Demo Map",
            Grid = new GridSettings
            {
                IsEnabled = true,
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };

        map.Rooms.Add(new Room
        {
            Id = "room-demo",
            Name = "Demo Room",
            Boundary = new WallGraph
            {
                Nodes =
                {
                    new WallNode { Id = "n1", Position = new Point(100, 100) },
                    new WallNode { Id = "n2", Position = new Point(500, 100) },
                    new WallNode { Id = "n3", Position = new Point(500, 400) },
                    new WallNode { Id = "n4", Position = new Point(100, 400) }
                },
                Edges =
                {
                    new WallEdge { Id = "e1", StartNodeId = "n1", EndNodeId = "n2" },
                    new WallEdge { Id = "e2", StartNodeId = "n2", EndNodeId = "n3" },
                    new WallEdge { Id = "e3", StartNodeId = "n3", EndNodeId = "n4" },
                    new WallEdge { Id = "e4", StartNodeId = "n4", EndNodeId = "n1" }
                }
            }
        });

        return map;
    }

    private string _greeting = string.Empty;
    public string Greeting
    {
        get => _greeting;
        set => SetProperty(ref _greeting, value);
    }
}