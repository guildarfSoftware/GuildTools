namespace GuildTools.Core.Modules;

/// <summary>
/// Event bus for inter-module communication.
/// Allows modules to communicate without direct coupling.
/// </summary>
public interface IEventBus
{
    /// <summary>
    /// Publishes an event to all subscribers.
    /// </summary>
    void Publish<TEvent>(TEvent evt) where TEvent : IDomainEvent;

    /// <summary>
    /// Subscribes to events of a specific type.
    /// Returns an IDisposable that can be used to unsubscribe.
    /// </summary>
    IDisposable Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IDomainEvent;
}

/// <summary>
/// Marker interface for domain events.
/// </summary>
public interface IDomainEvent
{
}