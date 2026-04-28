using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/clinical")]
    [UseMiddleware(typeof(AuthGuard))]
    public class ClinicalCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public ClinicalCrudHandler(AppDbContext db) => _db = db;

        [Get("prescriptions")]
        public async Task<List<Prescription>> GetPrescriptions() => await _db.Prescriptions.Include(p => p.Items).ToListAsync();

        [Post("prescriptions")]
        public async Task<Prescription> CreatePrescription(Prescription p)
        {
            p.Id = Guid.NewGuid();
            p.CreatedAt = DateTime.UtcNow;
            foreach (var item in p.Items) item.Id = Guid.NewGuid();
            _db.Prescriptions.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }
    }

    [Path("/finance")]
    [UseMiddleware(typeof(AuthGuard))]
    public class FinanceCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public FinanceCrudHandler(AppDbContext db) => _db = db;

        [Get("bills")]
        public async Task<List<Bill>> GetBills() => await _db.Bills.ToListAsync();

        [Get("sales")]
        public async Task<List<Sale>> GetSales() => await _db.Sales.ToListAsync();

        [Get("claims")]
        public async Task<List<Claim>> GetClaims() => await _db.Claims.ToListAsync();

        [Get("plans")]
        public async Task<List<Plan>> GetPlans() => await _db.Plans.ToListAsync();
    }

    [Path("/inventory")]
    [UseMiddleware(typeof(AuthGuard))]
    public class InventoryCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public InventoryCrudHandler(AppDbContext db) => _db = db;

        [Get("medicines")]
        public async Task<List<Medicine>> GetMedicines() => await _db.Medicines.ToListAsync();

        [Get("")]
        public async Task<List<InventoryStock>> GetStock() => await _db.InventoryStocks.ToListAsync();
    }

    [Path("/system")]
    [UseMiddleware(typeof(AuthGuard))]
    public class SystemCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public SystemCrudHandler(AppDbContext db) => _db = db;

        [Get("notifications")]
        public async Task<List<Notification>> GetNotifications() => await _db.Notifications.ToListAsync();
    }
}
