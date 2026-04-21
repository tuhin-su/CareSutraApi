using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/system")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class SystemCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public SystemCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        [Get("notifications")]
        [RequiredPermission("System", "Read")]
        public async Task<List<Notification>> GetUserNotifications()
        {
            // Usually we'd filter by current user ID, but this is a general CRUD
            return await _db.Notifications.ToListAsync();
        }

        [Post("notifications")]
        [RequiredPermission("System", "Manage")]
        public async Task<Notification> CreateNotification(Notification n)
        {
            n.Id = Guid.NewGuid();
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            return n;
        }
    }
}
