using EventDrivenArchitectureAssignment.Core;

namespace EventDrivenArchitectureAssignment.Infrastructure;

/// <summary>
/// The Event Broker is the central hub for our Event-Driven Architecture (EDA).
/// 
/// BROKER TOPOLOGY THEORY:
/// Unlike the Mediator topology (which uses a central orchestrator), the Broker topology 
/// is decentralized. Each component (Payment, Inventory, etc.) is responsible for 
/// reacting to events it cares about and publishing new events when it's done.
/// 
/// This makes the system highly decoupled and scalable, but harder to "trace" 
/// than a central workflow.
/// </summary>
public interface IEventBroker
{
    /// <summary>
    /// Producers call this to broadcast that "something happened".
    /// </summary>
    Task PublishAsync<T>(T @event) where T : IEvent;

    /// <summary>
    /// Consumers call this to register their interest in a specific type of event.
    /// </summary>
    void Subscribe<T>(Func<T, Task> handler) where T : IEvent;
}

public class SimpleEventBroker : IEventBroker
{
    private readonly Dictionary<Type, List<Delegate>> _handlers = new();
    private readonly IServiceProvider _serviceProvider;

    public SimpleEventBroker(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task PublishAsync<T>(T @event) where T : IEvent
    {
        var type = typeof(T);
        Console.WriteLine($"[Broker] Publishing event: {type.Name} (ID: {@event.Id})");

        if (_handlers.TryGetValue(type, out var handlers))
        {
            foreach (var handler in handlers.ToList())
            {
                if (handler is Func<T, Task> typedHandler)
                {
                    try 
                    {
                        await typedHandler(@event);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Broker] Error handling {type.Name}: {ex.Message}");
                    }
                }
            }
        }
    }

    public void Subscribe<T>(Func<T, Task> handler) where T : IEvent
    {
        var type = typeof(T);
        if (!_handlers.ContainsKey(type))
        {
            _handlers[type] = new List<Delegate>();
        }
        _handlers[type].Add(handler);
    }
}

/// <summary>
/// A simple service to store events so we can display them on the UI.
/// </summary>
public class EventHistoryService
{
    private readonly List<IEvent> _events = new();
    public IReadOnlyList<IEvent> Events => _events.AsReadOnly();

    public void AddEvent(IEvent @event)
    {
        _events.Add(@event);
    }

    public void Clear() => _events.Clear();
}
