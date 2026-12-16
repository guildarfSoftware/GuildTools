namespace GuildTools.Core.Modules;

/// <summary>
/// Contract for a module in the GuildTools system.
/// Modules are independent tools that can be loaded in the workspace.
/// </summary>
public interface IModule
{
    /// <summary>
    /// Unique identifier for the module.
    /// </summary>
    string ModuleId { get; }

    /// <summary>
    /// Human-readable display name for the module.
    /// </summary>
    string DisplayName { get; }

    /// <summary>
    /// Creates the ViewModel for this module's UI.
    /// </summary>
    object CreateViewModel();

    /// <summary>
    /// Called when the module is activated/opened in the workspace.
    /// </summary>
    void OnActivated();

    /// <summary>
    /// Called when the module is deactivated/closed in the workspace.
    /// </summary>
    void OnDeactivated();
}