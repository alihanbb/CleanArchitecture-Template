using App.Domain.Entities.Common;

namespace App.Domain.Entities
{
    public class Permission : BaseEntity<Guid>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string Category { get; set; } = default!;
        public List<RolePermission> RolePermissions { get; set; } = new();
    }
}
