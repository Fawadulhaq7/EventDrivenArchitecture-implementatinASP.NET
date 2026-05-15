using EventDrivenArchitectureAssignment.Infrastructure;
using EventDrivenArchitectureAssignment.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Register our Event Driven Architecture components
builder.Services.AddSingleton<IEventBroker, SimpleEventBroker>();
builder.Services.AddSingleton<EventHistoryService>();

// Register Domain Services
builder.Services.AddSingleton<OrderPlacementService>();
builder.Services.AddSingleton<PaymentService>();
builder.Services.AddSingleton<InventoryService>();
builder.Services.AddSingleton<WarehouseService>();
builder.Services.AddSingleton<FulfillmentService>();
builder.Services.AddSingleton<ShippingService>();
builder.Services.AddSingleton<NotificationService>();

var app = builder.Build();

// To ensure our event-driven services are "alive" and listening to the broker,
// we resolve them once at startup. In a production app, these might be HostedServices.
app.Services.GetRequiredService<PaymentService>();
app.Services.GetRequiredService<InventoryService>();
app.Services.GetRequiredService<WarehouseService>();
app.Services.GetRequiredService<FulfillmentService>();
app.Services.GetRequiredService<ShippingService>();
app.Services.GetRequiredService<NotificationService>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
