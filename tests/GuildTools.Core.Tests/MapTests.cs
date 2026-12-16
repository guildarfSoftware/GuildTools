using System;
using GuildTools.Core.Models;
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
    public void Map_CreatedAt_And_ModifiedAt_Are_Initialized()
    {
        var map = new Map();

        Assert.True(map.CreatedAt <= DateTime.UtcNow);
        Assert.True(map.ModifiedAt <= DateTime.UtcNow);
    }
}
