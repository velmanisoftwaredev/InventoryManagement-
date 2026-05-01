namespace InventoryManagement.Application.Interfaces
{
    public interface IStockNotifier
    {
        Task NotifyLowStockAsync(string productName, int quantity);
    }
}
