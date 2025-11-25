using App.Domain.Entities.Common;

namespace App.Domain.Entities
{
    public class User : BaseEntity<Guid>, IAuditEntity
    {
        public string Username { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public bool IsActive { get; set; } = true;
        public bool IsEmailConfirmed { get; set; } = false;
        public DateTime Created { get; set; }
        public DateTime? Updated { get; set; }


        public List<UserRole> UserRoles { get; set; } = new();
        public List<RefreshToken> RefreshTokens { get; set; } = new();
    }
}
