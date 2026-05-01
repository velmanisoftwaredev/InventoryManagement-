namespace InventoryManagement.Application.DTOs
{
    public class StockDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int LowStockThreshold { get; set; }
        public bool IsLowStock { get; set; }
    }

    public class UpdateStockDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
}