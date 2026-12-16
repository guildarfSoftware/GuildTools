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

    public Map Map { get; } = CreateDemoMap();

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

        map.Entities.Add(new Entity
        {
            Id = "entity-demo",
            Name = "Hero",
            Position = new Point(300, 250),
            Radius = 16,
            FillColor = new Color(70, 180, 120, 255)
        });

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