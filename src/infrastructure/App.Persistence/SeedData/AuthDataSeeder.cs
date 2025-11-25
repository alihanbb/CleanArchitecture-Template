using App.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace App.Persistence.SeedData
{
    public static class AuthDataSeeder
    {
        public static void SeedAuthData(this ModelBuilder modelBuilder)
        {
            var permissions = new List<Permission>
            {
                // Product Permissions
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Product.Read", Category = "Product", Description = "Ürün bilgilerini görüntüleyebilir" },
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111112"), Name = "Product.Create", Category = "Product", Description = "Yeni ürün oluşturabilir" },
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111113"), Name = "Product.Update", Category = "Product", Description = "Ürün bilgilerini güncelleyebilir" },
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111114"), Name = "Product.Delete", Category = "Product", Description = "Ürün silebilir" },
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111115"), Name = "Product.UpdateStock", Category = "Product", Description = "Ürün stok bilgisini güncelleyebilir" },
                new Permission { Id = Guid.Parse("11111111-1111-1111-1111-111111111116"), Name = "Product.Export", Category = "Product", Description = "Ürün listesini dışa aktarabilir" },
                
                // Category Permissions
                new Permission { Id = Guid.Parse("22222222-2222-2222-2222-222222222221"), Name = "Category.Read", Category = "Category", Description = "Kategori bilgilerini görüntüleyebilir" },
                new Permission { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Category.Create", Category = "Category", Description = "Yeni kategori oluşturabilir" },
                new Permission { Id = Guid.Parse("22222222-2222-2222-2222-222222222223"), Name = "Category.Update", Category = "Category", Description = "Kategori bilgilerini güncelleyebilir" },
                new Permission { Id = Guid.Parse("22222222-2222-2222-2222-222222222224"), Name = "Category.Delete", Category = "Category", Description = "Kategori silebilir" },
                
                // User Management Permissions
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333331"), Name = "User.Read", Category = "User", Description = "Kullanıcı bilgilerini görüntüleyebilir" },
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333332"), Name = "User.Create", Category = "User", Description = "Yeni kullanıcı oluşturabilir" },
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "User.Update", Category = "User", Description = "Kullanıcı bilgilerini güncelleyebilir" },
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333334"), Name = "User.Delete", Category = "User", Description = "Kullanıcı silebilir" },
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333335"), Name = "User.ChangeRole", Category = "User", Description = "Kullanıcı rollerini değiştirebilir" },
                new Permission { Id = Guid.Parse("33333333-3333-3333-3333-333333333336"), Name = "User.ResetPassword", Category = "User", Description = "Kullanıcı şifresini sıfırlayabilir" },
                
                // Role Management Permissions
                new Permission { Id = Guid.Parse("44444444-4444-4444-4444-444444444441"), Name = "Role.Read", Category = "Role", Description = "Rol bilgilerini görüntüleyebilir" },
                new Permission { Id = Guid.Parse("44444444-4444-4444-4444-444444444442"), Name = "Role.Create", Category = "Role", Description = "Yeni rol oluşturabilir" },
                new Permission { Id = Guid.Parse("44444444-4444-4444-4444-444444444443"), Name = "Role.Update", Category = "Role", Description = "Rol bilgilerini güncelleyebilir" },
                new Permission { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Role.Delete", Category = "Role", Description = "Rol silebilir" },
                new Permission { Id = Guid.Parse("44444444-4444-4444-4444-444444444445"), Name = "Role.AssignPermissions", Category = "Role", Description = "Role izin atayabilir" },
                
                // Report Permissions
                new Permission { Id = Guid.Parse("55555555-5555-5555-5555-555555555551"), Name = "Report.View", Category = "Report", Description = "Raporları görüntüleyebilir" },
                new Permission { Id = Guid.Parse("55555555-5555-5555-5555-555555555552"), Name = "Report.Export", Category = "Report", Description = "Raporları dışa aktarabilir" },
                new Permission { Id = Guid.Parse("55555555-5555-5555-5555-555555555553"), Name = "Report.Create", Category = "Report", Description = "Yeni rapor oluşturabilir" },
                
                // System Settings Permissions
                new Permission { Id = Guid.Parse("66666666-6666-6666-6666-666666666661"), Name = "Settings.View", Category = "Settings", Description = "Sistem ayarlarını görüntüleyebilir" },
                new Permission { Id = Guid.Parse("66666666-6666-6666-6666-666666666662"), Name = "Settings.Edit", Category = "Settings", Description = "Sistem ayarlarını düzenleyebilir" },
                
                // Audit Log Permissions
                new Permission { Id = Guid.Parse("77777777-7777-7777-7777-777777777771"), Name = "AuditLog.Read", Category = "AuditLog", Description = "Denetim kayıtlarını görüntüleyebilir" },
                new Permission { Id = Guid.Parse("77777777-7777-7777-7777-777777777772"), Name = "AuditLog.Export", Category = "AuditLog", Description = "Denetim kayıtlarını dışa aktarabilir" }
            };

            modelBuilder.Entity<Permission>().HasData(permissions);

            var adminRoleId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
            var userRoleId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
            var managerRoleId = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
            var editorRoleId = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
            var viewerRoleId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
            var auditorRoleId = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");

            var roles = new List<Role>
            {
                new Role 
                { 
                    Id = adminRoleId, 
                    Name = "Admin", 
                    Description = "Sistem yöneticisi - Tüm izinlere sahip, sistem genelinde tam yetki",
                    Created = DateTime.UtcNow
                },
                new Role 
                { 
                    Id = userRoleId, 
                    Name = "User", 
                    Description = "Normal kullanıcı - Sadece görüntüleme izinleri, temel okuma yetkileri",
                    Created = DateTime.UtcNow
                },
                new Role 
                { 
                    Id = managerRoleId, 
                    Name = "Manager", 
                    Description = "Yönetici - Ürün ve kategori yönetimi, raporlama ve operasyonel yetkiler",
                    Created = DateTime.UtcNow
                },
                new Role 
                { 
                    Id = editorRoleId, 
                    Name = "Editor", 
                    Description = "İçerik editörü - Ürün ve kategori oluşturma/güncelleme yetkisi",
                    Created = DateTime.UtcNow
                },
                new Role 
                { 
                    Id = viewerRoleId, 
                    Name = "Viewer", 
                    Description = "İzleyici - Sadece görüntüleme yetkisi, hiçbir değişiklik yapamaz",
                    Created = DateTime.UtcNow
                },
                new Role 
                { 
                    Id = auditorRoleId, 
                    Name = "Auditor", 
                    Description = "Denetçi - Denetim kayıtlarını görüntüleme ve raporlama yetkisi",
                    Created = DateTime.UtcNow
                }
            };

            modelBuilder.Entity<Role>().HasData(roles);

            var rolePermissions = new List<RolePermission>();

            // Admin - Tüm İzinler
            foreach (var permission in permissions)
            {
                rolePermissions.Add(new RolePermission
                {
                    RoleId = adminRoleId,
                    PermissionId = permission.Id
                });
            }

            // User - Sadece okuma izinleri
            rolePermissions.AddRange(new[]
            {
                new RolePermission { RoleId = userRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Product.Read
                new RolePermission { RoleId = userRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222221") }  // Category.Read
            });

            // Manager - Ürün, kategori yönetimi, raporlar ve ayarlar
            rolePermissions.AddRange(new[]
            {
                // Product permissions
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Product.Read
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111112") }, // Product.Create
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111113") }, // Product.Update
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111114") }, // Product.Delete
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111115") }, // Product.UpdateStock
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111116") }, // Product.Export
                
                // Category permissions
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222221") }, // Category.Read
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222222") }, // Category.Create
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222223") }, // Category.Update
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222224") }, // Category.Delete
                
                // Report permissions
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555551") }, // Report.View
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555552") }, // Report.Export
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555553") }, // Report.Create
                
                // User management (limited)
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("33333333-3333-3333-3333-333333333331") }, // User.Read
                
                // Settings view
                new RolePermission { RoleId = managerRoleId, PermissionId = Guid.Parse("66666666-6666-6666-6666-666666666661") }  // Settings.View
            });

            // Editor - Ürün ve kategori oluşturma/düzenleme
            rolePermissions.AddRange(new[]
            {
                // Product permissions (no delete)
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Product.Read
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111112") }, // Product.Create
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111113") }, // Product.Update
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111115") }, // Product.UpdateStock
                
                // Category permissions (no delete)
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222221") }, // Category.Read
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222222") }, // Category.Create
                new RolePermission { RoleId = editorRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222223") }  // Category.Update
            });

            // Viewer - Sadece tüm görüntüleme izinleri
            rolePermissions.AddRange(new[]
            {
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Product.Read
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222221") }, // Category.Read
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("33333333-3333-3333-3333-333333333331") }, // User.Read
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("44444444-4444-4444-4444-444444444441") }, // Role.Read
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555551") }, // Report.View
                new RolePermission { RoleId = viewerRoleId, PermissionId = Guid.Parse("66666666-6666-6666-6666-666666666661") }  // Settings.View
            });

            // Auditor - Denetim ve raporlama
            rolePermissions.AddRange(new[]
            {
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("77777777-7777-7777-7777-777777777771") }, // AuditLog.Read
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("77777777-7777-7777-7777-777777777772") }, // AuditLog.Export
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555551") }, // Report.View
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("55555555-5555-5555-5555-555555555552") }, // Report.Export
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("11111111-1111-1111-1111-111111111111") }, // Product.Read
                new RolePermission { RoleId = auditorRoleId, PermissionId = Guid.Parse("22222222-2222-2222-2222-222222222221") }  // Category.Read
            });

            modelBuilder.Entity<RolePermission>().HasData(rolePermissions);

            // Seed Demo Users
            var adminUserId = Guid.Parse("99999999-9999-9999-9999-999999999999");
            var managerUserId = Guid.Parse("88888888-8888-8888-8888-888888888888");
            var editorUserId = Guid.Parse("77777777-7777-7777-7777-777777777777");
            var regularUserId = Guid.Parse("66666666-6666-6666-6666-666666666666");

            var users = new List<User>
            {
                new User
                {
                    Id = adminUserId,
                    Username = "admin",
                    Email = "admin@example.com",
                    // Password: Admin123!
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                    FirstName = "System",
                    LastName = "Administrator",
                    IsActive = true,
                    IsEmailConfirmed = true,
                    Created = DateTime.UtcNow
                },
                new User
                {
                    Id = managerUserId,
                    Username = "manager",
                    Email = "manager@example.com",
                    // Password: Manager123!
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager123!"),
                    FirstName = "John",
                    LastName = "Manager",
                    IsActive = true,
                    IsEmailConfirmed = true,
                    Created = DateTime.UtcNow
                },
                new User
                {
                    Id = editorUserId,
                    Username = "editor",
                    Email = "editor@example.com",
                    // Password: Editor123!
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Editor123!"),
                    FirstName = "Jane",
                    LastName = "Editor",
                    IsActive = true,
                    IsEmailConfirmed = true,
                    Created = DateTime.UtcNow
                },
                new User
                {
                    Id = regularUserId,
                    Username = "user",
                    Email = "user@example.com",
                    // Password: User123!
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
                    FirstName = "Regular",
                    LastName = "User",
                    IsActive = true,
                    IsEmailConfirmed = true,
                    Created = DateTime.UtcNow
                }
            };

            modelBuilder.Entity<User>().HasData(users);

            // Assign roles to demo users
            var userRoles = new List<UserRole>
            {
                new UserRole { UserId = adminUserId, RoleId = adminRoleId, Created = DateTime.UtcNow },
                new UserRole { UserId = managerUserId, RoleId = managerRoleId, Created = DateTime.UtcNow },
                new UserRole { UserId = editorUserId, RoleId = editorRoleId, Created = DateTime.UtcNow },
                new UserRole { UserId = regularUserId, RoleId = userRoleId, Created = DateTime.UtcNow }
            };

            modelBuilder.Entity<UserRole>().HasData(userRoles);
        }
    }
}
