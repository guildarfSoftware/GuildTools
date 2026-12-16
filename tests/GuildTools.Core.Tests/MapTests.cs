using System;
using GuildTools.Core.Models;
using GuildTools.Core.Services;
using Xunit;

namespace GuildTools.Core.Tests;

public class MapTests
{
    [Fact]
    public void NewMap_Has_DefaultLayers_And_DefaultGrid()
    {
        var map = new Map
        {
            Name = "Test Map"
        };

        Assert.Equal("Test Map", map.Name);
        Assert.False(map.Grid.IsEnabled);
        Assert.False(map.Grid.SnappingEnabled);
        Assert.Equal(5.0, map.Grid.CellSizeFeet);
        Assert.Equal(20.0, map.Grid.PixelsPerFoot);
        Assert.Empty(map.Rooms);
        Assert.Empty(map.FreeWalls);
        Assert.Empty(map.Entities);
    }

    [Fact]
    public void Serializer_RoundTripsMap()
    {
        var serializer = new MapSerializer();
        var map = new Map
        {
            Name = "Round Trip",
            Grid = new GridSettings
            {
                IsEnabled = true,
                SnappingEnabled = true,
                CellSizeFeet = 5,
                PixelsPerFoot = 20
            }
        };

        var json = serializer.Serialize(map);
        var restored = serializer.Deserialize(json);

        Assert.Equal(map.Name, restored.Name);
        Assert.Equal(map.Grid.CellSizeFeet, restored.Grid.CellSizeFeet);
        Assert.Equal(map.Grid.PixelsPerFoot, restored.Grid.PixelsPerFoot);
    }

    [Fact]
    public void Serializer_RejectsInvalidFormat()
    {
        var serializer = new MapSerializer();

        Assert.Throws<InvalidDataException>(() =>
            serializer.Deserialize("{\"format\":\"other\",\"version\":1,\"map\":{}}"));
    }

    [Fact]
    public void Map_CreatedAt_And_ModifiedAt_Are_Initialized()
    {
        var map = new Map();

        Assert.True(map.CreatedAt <= DateTime.UtcNow);
        Assert.True(map.ModifiedAt <= DateTime.UtcNow);
    }
}
