using App.Domain.Entities;

namespace App.Application.Contracts.Persistence
{
    public interface IRoleRepository : IGenericRepository<Role, Guid>
    {
        Task<Role?> GetRoleWithPermissionsAsync(Guid roleId);
        Task<List<Role>> GetRolesWithPermissionsAsync();
        Task<Role?> GetByNameAsync(string roleName);
    }
}
