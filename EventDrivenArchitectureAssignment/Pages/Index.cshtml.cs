using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EventDrivenArchitectureAssignment.Infrastructure;
using EventDrivenArchitectureAssignment.Services;
using EventDrivenArchitectureAssignment.Core;

namespace EventDrivenArchitectureAssignment.Pages;

public class IndexModel : PageModel
{
    private readonly OrderPlacementService _orderService;
    private readonly EventHistoryService _historyService;

    public IndexModel(OrderPlacementService orderService, EventHistoryService historyService)
    {
        _orderService = orderService;
        _historyService = historyService;
    }

    public List<IEvent> History { get; set; } = new();

    public void OnGet()
    {
        History = _historyService.Events.ToList();
    }

    public async Task<IActionResult> OnPostPlaceOrderAsync(string customerName, string itemName)
    {
        await _orderService.PlaceOrderAsync(customerName ?? "Anonymous", itemName ?? "Gadget", 1);
        
        // Wait a tiny bit for the events to ripple so they show up on the immediate refresh
        await Task.Delay(100); 
        
        return RedirectToPage();
    }

    public IActionResult OnPostClear()
    {
        _historyService.Clear();
        return RedirectToPage();
    }
}
