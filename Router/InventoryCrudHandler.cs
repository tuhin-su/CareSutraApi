using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/inventory")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class InventoryCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public InventoryCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        #region Medicines
        [Get("medicines")]
        [RequiredPermission("Inventory", "Read")]
        public async Task<List<Medicine>> GetMedicines() => await _db.Medicines.ToListAsync();

        [Post("medicines")]
        [RequiredPermission("Inventory", "Create")]
        public async Task<Medicine> CreateMedicine(Medicine m)
        {
            m.Id = Guid.NewGuid();
            m.CreatedAt = DateTime.UtcNow;
            _db.Medicines.Add(m);
            await _db.SaveChangesAsync();
            return m;
        }
        #endregion

        #region Inventory
        [Get("")]
        [RequiredPermission("Inventory", "Read")]
        public async Task<List<Inventory>> GetInventory(Guid? facilityId)
        {
            if (facilityId.HasValue) return await _db.Inventories.Where(i => i.FacilityId == facilityId).ToListAsync();
            return await _db.Inventories.ToListAsync();
        }

        [Post("")]
        [RequiredPermission("Inventory", "Update")]
        public async Task<Inventory> UpdateStock(Inventory inv)
        {
            inv.Id = Guid.NewGuid();
            _db.Inventories.Add(inv);
            await _db.SaveChangesAsync();
            return inv;
        }
        #endregion
    }
}
