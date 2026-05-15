# Event-Driven Architecture (EDA) Implementation in ASP.NET Core

This repository demonstrates a clean, decoupled implementation of an **Event-Driven Architecture (EDA)** using the **Broker Topology**. It's designed to showcase how different microservices or domain components can communicate asynchronously through events without being aware of each other's existence.

## 🚀 Key Features

- **Decoupled Services**: Each service (Payment, Inventory, Shipping, etc.) is completely independent.
- **Broker Topology**: Uses a central `IEventBroker` to facilitate communication, avoiding the complexity of a central mediator.
- **Event Immutability**: All events are defined as C# `records` to ensure they are immutable snapshots of the past.
- **Asynchronous Processing**: Simulated real-world delays to demonstrate the non-blocking nature of EDA.
- **UI Integration**: A Razor Pages front-end that visualizes the event flow in real-time.

## 🏗️ Architecture Overview

The system follows a reactive flow:
1. **Order Service** publishes an `OrderCreatedEvent`.
2. **Payment Service** & **Inventory Service** react to the creation.
3. **Payment Service** publishes `PaymentAppliedEvent`.
4. **Fulfillment Service** waits for payment and then triggers `OrderFulfilledEvent`.
5. **Shipping Service** finally ships the item.
6. **Notification Service** listens to various events to keep the "customer" informed.

## 📂 Project Structure

- **/Core**: Contains the `IEvent` interface and all domain events.
- **/Infrastructure**: Contains the `SimpleEventBroker` implementation.
- **/Services**: Contains the domain services that act as producers and consumers.
- **/Pages**: Front-end visualization of the event history.

## 🛠️ Getting Started

1. Clone the repository.
2. Open the solution in **Visual Studio 2022** or use `dotnet run`.
3. Navigate to the home page to start placing orders and watching the events trigger across the system.

---
*Developed for educational purposes to demonstrate EDA patterns in modern .NET applications.*
