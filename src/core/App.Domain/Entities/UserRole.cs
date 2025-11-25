using App.Domain.Entities.Common;

namespace App.Domain.Entities
{
    public class UserRole : IAuditEntity
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }


        public User User { get; set; } = default!;
        public Role Role { get; set; } = default!;
    }
}
