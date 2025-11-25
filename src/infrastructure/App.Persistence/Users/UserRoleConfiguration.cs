using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace App.Persistence.Users
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles");

            // Composite Primary Key
            builder.HasKey(x => new { x.UserId, x.RoleId });

            builder.Property(x => x.Created)
                .IsRequired();

            // Relationships configured in User and Role configurations
        }
    }
}
