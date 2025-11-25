using App.Domain.Entities.Common;

namespace App.Domain.Entities
{
    public class Role : BaseEntity<Guid>, IAuditEntity
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }

        
        public List<UserRole> UserRoles { get; set; } = new();
        public List<RolePermission> RolePermissions { get; set; } = new();
    }
}
