using System;
using System.Linq;
using System.Threading.Tasks;
using BabyQueen.BAL.Interfaces;
using BabyQueen.DAL;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.BAL
{
    public class PermissionService : IPermissionService
    {
        private readonly AppDbContext _context;

        public PermissionService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> HasPermissionAsync(Guid userId, string module, string action, Guid? organizationId = null)
        {
            // 1. Get the permission ID
            var permission = await _context.Permissions
                .FirstOrDefaultAsync(p => p.Module == module && p.Action == action);
            
            if (permission == null) return false;

            // 2. Check for explicit direct user permission (Deny takes precedence)
            var directPermission = await _context.UserPermissions
                .FirstOrDefaultAsync(up => up.UserId == userId && up.PermissionId == permission.Id);
            
            if (directPermission != null)
            {
                return directPermission.IsAllowed;
            }

            // 3. Check for role-based permissions
            // If organizationId is provided, check roles within that organization.
            // If not, maybe check across all organizations? 
            // Usually, specific actions are context-dependent.
            
            var query = _context.UserOrganizations
                .Where(uo => uo.UserId == userId && uo.IsActive);

            if (organizationId.HasValue)
            {
                query = query.Where(uo => uo.OrganizationId == organizationId.Value);
            }

            var hasRolePermission = await query
                .Join(_context.RolePermissions, 
                    uo => uo.RoleId, 
                    rp => rp.RoleId, 
                    (uo, rp) => rp.PermissionId)
                .AnyAsync(pid => pid == permission.Id);

            return hasRolePermission;
        }
    }
}
