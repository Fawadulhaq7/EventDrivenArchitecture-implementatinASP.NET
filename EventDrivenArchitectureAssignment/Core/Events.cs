namespace EventDrivenArchitectureAssignment.Core;

/// <summary>
/// Base interface for all events in our system.
/// Events are immutable records of something that happened in the past.
/// </summary>
/// <summary>
    /// Represents a generic event within the system.
    /// All events contain a unique identifier and a timestamp.
    /// </summary>
    public interface IEvent
    {
    Guid Id { get; }
    DateTime Timestamp { get; }
}

/// <summary>
    /// Event indicating that an order has been placed.
    /// </summary>
    /// <param name="CustomerName">Name of the customer placing the order.</param>
    /// <param name="ItemName">Name of the ordered item.</param>
    /// <param name="Quantity">Quantity ordered.</param>
    public record OrderPlacedEvent(string CustomerName, string ItemName, int Quantity) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event fired when a new order is created in the system.
    /// </summary>
    /// <param name="OrderId">Unique identifier for the order.</param>
    /// <param name="ItemName">Item associated with the order.</param>
    public record OrderCreatedEvent(Guid OrderId, string ItemName) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event indicating that a payment has been successfully applied to an order.
    /// </summary>
    /// <param name="OrderId">Identifier of the order.</param>
    /// <param name="Amount">Amount paid.</param>
    public record PaymentAppliedEvent(Guid OrderId, decimal Amount) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event indicating that a payment was denied for an order.
    /// </summary>
    /// <param name="OrderId">Identifier of the order.</param>
    /// <param name="Reason">Reason for denial.</param>
    public record PaymentDeniedEvent(Guid OrderId, string Reason) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event fired when inventory for an order is updated.
    /// </summary>
    /// <param name="OrderId">Identifier of the order.</param>
    /// <param name="ItemName">Item whose inventory changed.</param>
    /// <param name="RemainingStock">Remaining stock after update.</param>
    public record InventoryUpdatedEvent(Guid OrderId, string ItemName, int RemainingStock) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event indicating that inventory has been resupplied.
    /// </summary>
    /// <param name="ItemName">Item that was restocked.</param>
    /// <param name="NewStock">New total stock after resupply.</param>
    public record InventoryResuppliedEvent(string ItemName, int NewStock) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event indicating that an order has been fulfilled.
    /// </summary>
    /// <param name="OrderId">Identifier of the fulfilled order.</param>
    public record OrderFulfilledEvent(Guid OrderId) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event fired when an order has been shipped.
    /// </summary>
    /// <param name="OrderId">Identifier of the shipped order.</param>
    /// <param name="TrackingNumber">Carrier tracking number.</param>
    public record OrderShippedEvent(Guid OrderId, string TrackingNumber) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}

/// <summary>
    /// Event indicating an email has been sent regarding an order.
    /// </summary>
    /// <param name="OrderId">Identifier of the related order.</param>
    /// <param name="Recipient">Email recipient.</param>
    /// <param name="Subject">Subject line of the email.</param>
    public record EmailSentEvent(Guid OrderId, string Recipient, string Subject) : IEvent
    {
    public Guid Id { get; } = Guid.NewGuid();
    public DateTime Timestamp { get; } = DateTime.UtcNow;
}
