using EventDrivenArchitectureAssignment.Core;
using EventDrivenArchitectureAssignment.Infrastructure;

namespace EventDrivenArchitectureAssignment.Services;

/// <summary>
/// This service handles the initial "Place Order" command.
/// It emits the [order-created] event.
/// 
/// In EDA, we call this an "Initiating Event".
/// </summary>
public class OrderPlacementService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public OrderPlacementService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
    }

    public async Task PlaceOrderAsync(string customer, string item, int qty)
    {
        var orderId = Guid.NewGuid();
        var @event = new OrderCreatedEvent(orderId, item);
        
        _history.AddEvent(new OrderPlacedEvent(customer, item, qty));
        _history.AddEvent(@event);
        
        await _broker.PublishAsync(@event);
    }
}

/// <summary>
/// Listens for [order-created] and processes payment.
/// Emits [payment-applied] or [payment-denied].
/// </summary>
public class PaymentService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public PaymentService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        _broker.Subscribe<OrderCreatedEvent>(HandleOrderCreatedAsync);
    }

    private async Task HandleOrderCreatedAsync(OrderCreatedEvent @event)
    {
        // Simulate processing delay
        await Task.Delay(500);
        
        // Randomly succeed or fail for demonstration
        if (new Random().NextDouble() > 0.1)
        {
            var success = new PaymentAppliedEvent(@event.OrderId, 99.99m);
            _history.AddEvent(success);
            await _broker.PublishAsync(success);
        }
        else
        {
            var failure = new PaymentDeniedEvent(@event.OrderId, "Insufficient Funds");
            _history.AddEvent(failure);
            await _broker.PublishAsync(failure);
        }
    }
}

/// <summary>
/// Listens for [order-created] and checks inventory.
/// Emits [inventory-updated].
/// </summary>
public class InventoryService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public InventoryService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        _broker.Subscribe<OrderCreatedEvent>(HandleOrderCreatedAsync);
    }

    private async Task HandleOrderCreatedAsync(OrderCreatedEvent @event)
    {
        await Task.Delay(300);
        var updated = new InventoryUpdatedEvent(@event.OrderId, @event.ItemName, 42);
        _history.AddEvent(updated);
        await _broker.PublishAsync(updated);
    }
}

/// <summary>
/// Listens for [inventory-updated] and handles restocking.
/// Emits [inventory-resupplied].
/// </summary>
public class WarehouseService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public WarehouseService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        _broker.Subscribe<InventoryUpdatedEvent>(HandleInventoryUpdatedAsync);
    }

    private async Task HandleInventoryUpdatedAsync(InventoryUpdatedEvent @event)
    {
        await Task.Delay(800);
        var resupplied = new InventoryResuppliedEvent(@event.ItemName, 100);
        _history.AddEvent(resupplied);
        await _broker.PublishAsync(resupplied);
    }
}

/// <summary>
/// Listens for [payment-applied] and fulfills the order.
/// Emits [order-fulfilled].
/// </summary>
public class FulfillmentService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public FulfillmentService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        _broker.Subscribe<PaymentAppliedEvent>(HandlePaymentAppliedAsync);
    }

    private async Task HandlePaymentAppliedAsync(PaymentAppliedEvent @event)
    {
        await Task.Delay(600);
        var fulfilled = new OrderFulfilledEvent(@event.OrderId);
        _history.AddEvent(fulfilled);
        await _broker.PublishAsync(fulfilled);
    }
}

/// <summary>
/// Listens for [order-fulfilled] and ships the package.
/// Emits [order-shipped].
/// </summary>
public class ShippingService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public ShippingService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        _broker.Subscribe<OrderFulfilledEvent>(HandleOrderFulfilledAsync);
    }

    private async Task HandleOrderFulfilledAsync(OrderFulfilledEvent @event)
    {
        await Task.Delay(1000);
        var shipped = new OrderShippedEvent(@event.OrderId, $"TRK-{Guid.NewGuid().ToString()[..8].ToUpper()}");
        _history.AddEvent(shipped);
        await _broker.PublishAsync(shipped);
    }
}

/// <summary>
/// Listens to various events to send notifications.
/// Emits [email-sent].
/// </summary>
public class NotificationService
{
    private readonly IEventBroker _broker;
    private readonly EventHistoryService _history;

    public NotificationService(IEventBroker broker, EventHistoryService history)
    {
        _broker = broker;
        _history = history;
        
        // Subscribe to multiple events
        _broker.Subscribe<OrderCreatedEvent>(e => SendEmail(e.OrderId, "Order Confirmed"));
        _broker.Subscribe<PaymentDeniedEvent>(e => SendEmail(e.OrderId, "Payment Failed"));
        _broker.Subscribe<OrderShippedEvent>(e => SendEmail(e.OrderId, "Your Order is on the way!"));
    }

    private async Task SendEmail(Guid orderId, string subject)
    {
        var email = new EmailSentEvent(orderId, "customer@example.com", subject);
        _history.AddEvent(email);
        await _broker.PublishAsync(email);
    }
}
