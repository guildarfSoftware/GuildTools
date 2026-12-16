using System.Globalization;

namespace GuildTools.Core.Services;

/// <summary>
/// Simple dictionary-based localization service supporting ES and EN.
/// </summary>
public sealed class LocalizationService : ILocalizationService
{
    private readonly Dictionary<string, Dictionary<string, string>> _resources = new();

    private CultureInfo _currentCulture;

    public LocalizationService()
    {
        SupportedCultures = new[]
        {
            new CultureInfo("es"),
            new CultureInfo("en"),
        };

        _currentCulture = SupportedCultures[0];

        // Spanish (default)
        _resources["es"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["AppTitle"] = "GuildTools",
            ["MainWindowTitle"] = "Editor de Mapas DnD",
            ["Language"] = "Idioma",
            ["NewMap"] = "Nuevo Mapa",
            ["OpenMap"] = "Abrir Mapa",
            ["SaveMap"] = "Guardar Mapa",
            ["Grid"] = "Cuadrícula",
            ["ToggleGrid"] = "Mostrar/Ocultar Cuadrícula",
            ["SnapToGrid"] = "Ajustar a Cuadrícula",
            ["AddRoom"] = "Añadir Habitación",
            ["AddDecoration"] = "Añadir Decoración",
            ["SelectTool"] = "Seleccionar",
            ["MoveTool"] = "Mover",
            ["Welcome"] = "¡Bienvenido a GuildTools!",
            ["StatusReady"] = "Listo",
        };

        // English
        _resources["en"] = new(StringComparer.OrdinalIgnoreCase)
        {
            ["AppTitle"] = "GuildTools",
            ["MainWindowTitle"] = "DnD Map Editor",
            ["Language"] = "Language",
            ["NewMap"] = "New Map",
            ["OpenMap"] = "Open Map",
            ["SaveMap"] = "Save Map",
            ["Grid"] = "Grid",
            ["ToggleGrid"] = "Toggle Grid",
            ["SnapToGrid"] = "Snap to Grid",
            ["AddRoom"] = "Add Room",
            ["AddDecoration"] = "Add Decoration",
            ["SelectTool"] = "Select",
            ["MoveTool"] = "Move",
            ["Welcome"] = "Welcome to GuildTools!",
            ["StatusReady"] = "Ready",
        };
    }

    public IReadOnlyList<CultureInfo> SupportedCultures { get; }

    public CultureInfo CurrentCulture
    {
        get => _currentCulture;
        set
        {
            if (_currentCulture == value) return;
            _currentCulture = value;
            CurrentCultureChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public event EventHandler? CurrentCultureChanged;

    public string GetString(string key)
    {
        var cultureName = _currentCulture.Name;
        if (!_resources.TryGetValue(cultureName, out var dict))
        {
            cultureName = "en";
            dict = _resources["en"];
        }

        return dict.TryGetValue(key, out var value) ? value : $"[{key}]";
    }
}