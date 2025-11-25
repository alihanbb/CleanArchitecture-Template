using App.Domain.Entities;

namespace App.Application.Contracts.Persistence
{
    public interface IPermissionRepository : IGenericRepository<Permission, Guid>
    {
        Task<Permission?> GetByNameAsync(string permissionName);
        Task<List<Permission>> GetByCategoryAsync(string category);
    }
}
