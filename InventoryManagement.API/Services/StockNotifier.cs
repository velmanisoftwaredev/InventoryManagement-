using InventoryManagement.API.Hubs;
using InventoryManagement.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace InventoryManagement.API.Services
{
    public class StockNotifier : IStockNotifier
    {
        private readonly IHubContext<StockHub> _hubContext;

        public StockNotifier(IHubContext<StockHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task NotifyLowStockAsync(string productName, int quantity)
        {
            await _hubContext.Clients.All.SendAsync(
                "ReceiveLowStockAlert", productName, quantity);
        }
    }
}
