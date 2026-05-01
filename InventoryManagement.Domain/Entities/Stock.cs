using InventoryManagement.Domain.Common;

namespace InventoryManagement.Domain.Entities
{
    public class Stock : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
        public int Quantity { get; set; }
        public int LowStockThreshold { get; set; } = 10;
        public bool IsLowStock => Quantity <= LowStockThreshold;
    }
}
