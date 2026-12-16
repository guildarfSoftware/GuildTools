using System.Globalization;
using System.Collections.ObjectModel;

namespace GuildTools.Core.Services;

/// <summary>
/// Provides localized string resources for the application UI.
/// </summary>
public interface ILocalizationService
{
    /// <summary>
    /// Gets the list of supported cultures.
    /// </summary>
    IReadOnlyList<CultureInfo> SupportedCultures { get; }

    /// <summary>
    /// Gets or sets the current UI culture.
    /// </summary>
    CultureInfo CurrentCulture { get; set; }

    /// <summary>
    /// Raised when the current culture changes.
    /// </summary>
    event EventHandler? CurrentCultureChanged;

    /// <summary>
    /// Gets a localized string for the given key.
    /// </summary>
    string GetString(string key);
}