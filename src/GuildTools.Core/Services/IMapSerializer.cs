using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Serializes and deserializes maps to/from JSON format with versioning support.
/// </summary>
public interface IMapSerializer
{
    /// <summary>
    /// Serializes a map to a JSON string.
    /// </summary>
    string Serialize(Map map);

    /// <summary>
    /// Deserializes a map from a JSON string.
    /// </summary>
    Map Deserialize(string json);

    /// <summary>
    /// Gets the supported format identifier.
    /// </summary>
    string FormatIdentifier { get; }

    /// <summary>
    /// Gets the current version supported by this serializer.
    /// </summary>
    int CurrentVersion { get; }
}