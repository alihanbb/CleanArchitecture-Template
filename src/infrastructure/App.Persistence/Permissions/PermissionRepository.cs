using App.Application.Contracts.Persistence;
using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Persistence.Permissions
{
    public class PermissionRepository : GenericRepository<Permission, Guid>, IPermissionRepository
    {
        public PermissionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Permission?> GetByNameAsync(string permissionName)
        {
            return await Context.Permissions
                .FirstOrDefaultAsync(p => p.Name == permissionName);
        }

        public async Task<List<Permission>> GetByCategoryAsync(string category)
        {
            return await Context.Permissions
                .Where(p => p.Category == category)
                .ToListAsync();
        }
    }
}
