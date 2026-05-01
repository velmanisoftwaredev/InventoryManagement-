using InventoryManagement.Domain.Common;

namespace InventoryManagement.Domain.Entities
{
    public class AppUser : BaseEntity
    {
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff";
    }
}
