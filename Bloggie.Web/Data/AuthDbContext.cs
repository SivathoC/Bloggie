using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Bloggie.Web.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        /// <summary>
        ///  Constructor for AuthDbContext which takes DbContextOptions and passes it to the base class constructor
        ///  
        /// </summary>
        /// <param name="options"></param>
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {

        }

        /// <summary>
        ///   ONModelCreating method is overridden to seed the database with initial data for roles and a super admin user.
        /// </summary>
        /// <param name="builder"></param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //Seed Role (User, Admin, SuperAdmin)
            var adminRoleId = "7ab17909-d9e3-4631-bfb5-e2de9c25b46a";
            var superAdminRoleId = "78a8cd8b-5cd2-4ecb-8dc7-ef979c7d5e8a";
            var userRoleId = "da259833-5ce1-4d6b-b9ca-70ee07cf284e";

            var roles = new List<IdentityRole>() {
                new IdentityRole {
                    Name = "Admin",
                    NormalizedName = "Admin",
                    Id = adminRoleId,
                    ConcurrencyStamp = adminRoleId
                },
                new IdentityRole {
                    Name = "SuperAdmin",
                    NormalizedName = "SuperAdmin",
                    Id = superAdminRoleId,
                    ConcurrencyStamp = superAdminRoleId
                },
                new IdentityRole {
                    Name = "User",
                    NormalizedName = "User",
                    Id = userRoleId,
                    ConcurrencyStamp = userRoleId
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);

            //Seed SuperAdminUser
            var superAdminId = "944d4c05-cb20-4d77-89a7-761ca5978c39";
            /// super admin user details
            var superAdminUser = new IdentityUser
            {
                UserName = "superadmin@bloggie.com",
                Email = "superadmin@bloggie.com",
                NormalizedEmail = "superadmin@bloggie.com".ToUpper(),
                NormalizedUserName = "superadmin@bloggie.com".ToUpper(),
                Id = superAdminId
            };
            /// password for super admin user is password1234$
            superAdminUser.PasswordHash = new PasswordHasher<IdentityUser>()
                .HashPassword(superAdminUser, "password1234$");

            builder.Entity<IdentityUser>().HasData(superAdminUser);

            /// Add All roles to SuperAdmin
            var superAdminRoles = new List<IdentityUserRole<string>>
            {               
                new IdentityUserRole<string> 
                {
                    RoleId = adminRoleId,
                    UserId = superAdminId
                }, 
                new IdentityUserRole<string>
                {
                    RoleId =superAdminRoleId,
                    UserId = superAdminId
                },
                new IdentityUserRole<string> 
                {
                    RoleId = userRoleId,
                    UserId = superAdminId
                }
            };

            builder.Entity<IdentityUserRole<string>>().HasData(superAdminRoles);

        }
    }
}
