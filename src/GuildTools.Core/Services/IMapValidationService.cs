using GuildTools.Core.Models;

namespace GuildTools.Core.Services;

/// <summary>
/// Validates map data integrity and structure.
/// </summary>
public interface IMapValidationService
{
    /// <summary>
    /// Validates a complete map and returns a list of validation results.
    /// </summary>
    IReadOnlyList<ValidationResult> Validate(Map map);

    /// <summary>
    /// Validates a WallGraph structure.
    /// </summary>
    IReadOnlyList<ValidationResult> ValidateWallGraph(WallGraph graph, string context);

    /// <summary>
    /// Validates that a room boundary forms a single closed cycle.
    /// </summary>
    IReadOnlyList<ValidationResult> ValidateRoomBoundary(Room room);
}

/// <summary>
/// Represents a validation result (error or warning).
/// </summary>
public record ValidationResult(bool IsError, string Message, string? Context = null)
{
    public static ValidationResult Error(string message, string? context = null) =>
        new(true, message, context);

    public static ValidationResult Warning(string message, string? context = null) =>
        new(false, message, context);
}
