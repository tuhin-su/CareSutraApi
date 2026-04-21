using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/identity")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class IdentityCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public IdentityCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        #region Users CRUD
        [Get("users")]
        [RequiredPermission("Users", "Read")]
        public async Task<List<User>> GetUsers() => await _db.Users.ToListAsync();

        [Get("users/{id}")]
        [RequiredPermission("Users", "Read")]
        public async Task<object> GetUserById(Guid id)
        {
            var user = await _db.Users.FindAsync(id);
            if (user == null) return Results.NotFound();
            return user;
        }

        [Put("users/{id}")]
        [RequiredPermission("Users", "Update")]
        public async Task<object> UpdateUser(Guid id, User user)
        {
            var existing = await _db.Users.FindAsync(id);
            if (existing == null) return Results.NotFound();
            existing.Name = user.Name;
            existing.Phone = user.Phone;
            await _db.SaveChangesAsync();
            return existing;
        }
        #endregion

        #region Roles CRUD
        [Get("roles")]
        [RequiredPermission("Roles", "Read")]
        public async Task<List<Role>> GetRoles() => await _db.Roles.ToListAsync();

        [Post("roles")]
        [RequiredPermission("Roles", "Create")]
        public async Task<Role> CreateRole(Role role)
        {
            role.Id = Guid.NewGuid();
            role.CreatedAt = DateTime.UtcNow;
            _db.Roles.Add(role);
            await _db.SaveChangesAsync();
            return role;
        }
        #endregion

        #region Permissions CRUD
        [Get("permissions")]
        [RequiredPermission("Permissions", "Read")]
        public async Task<List<Permission>> GetPermissions() => await _db.Permissions.ToListAsync();

        [Post("role-permissions")]
        [RequiredPermission("Roles", "Manage")]
        public async Task<RolePermission> AssignPermissionToRole(RolePermission rp)
        {
            rp.Id = Guid.NewGuid();
            _db.RolePermissions.Add(rp);
            await _db.SaveChangesAsync();
            return rp;
        }

        [Post("user-permissions")]
        [RequiredPermission("Users", "Manage")]
        public async Task<UserPermission> AssignPermissionToUser(UserPermission up)
        {
            up.Id = Guid.NewGuid();
            _db.UserPermissions.Add(up);
            await _db.SaveChangesAsync();
            return up;
        }
        #endregion
    }
}
