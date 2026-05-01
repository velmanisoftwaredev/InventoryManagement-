using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Application.Interfaces
{
    public interface IAuthRepository
    {
        Task<AppUser?> GetByUsernameAsync(string username);
        Task AddAsync(AppUser user);
    }
}
