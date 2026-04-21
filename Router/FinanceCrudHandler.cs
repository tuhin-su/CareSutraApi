using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/finance")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class FinanceCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public FinanceCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        #region Bills
        [Get("bills")]
        [RequiredPermission("Finance", "Read")]
        public async Task<List<Bill>> GetBills(Guid? patientId)
        {
            var query = _db.Bills.Include(b => b.Items).AsQueryable();
            if (patientId.HasValue) query = query.Where(b => b.PatientId == patientId);
            return await query.ToListAsync();
        }

        [Post("bills")]
        [RequiredPermission("Finance", "Create")]
        public async Task<Bill> CreateBill(Bill bill)
        {
            bill.Id = Guid.NewGuid();
            bill.CreatedAt = DateTime.UtcNow;
            if (bill.Items != null) foreach (var i in bill.Items) i.Id = Guid.NewGuid();
            _db.Bills.Add(bill);
            await _db.SaveChangesAsync();
            return bill;
        }
        #endregion

        #region Sales
        [Get("sales")]
        [RequiredPermission("Sales", "Read")]
        public async Task<List<Sale>> GetSales() => await _db.Sales.Include(s => s.Items).ToListAsync();

        [Post("sales")]
        [RequiredPermission("Sales", "Create")]
        public async Task<Sale> CreateSale(Sale sale)
        {
            sale.Id = Guid.NewGuid();
            sale.CreatedAt = DateTime.UtcNow;
            if (sale.Items != null) foreach (var i in sale.Items) i.Id = Guid.NewGuid();
            _db.Sales.Add(sale);
            await _db.SaveChangesAsync();
            return sale;
        }
        #endregion

        #region Claims & Plans
        [Get("claims")]
        [RequiredPermission("Claims", "Read")]
        public async Task<List<Claim>> GetClaims() => await _db.Claims.ToListAsync();

        [Post("claims")]
        [RequiredPermission("Claims", "Create")]
        public async Task<Claim> CreateClaim(Claim c)
        {
            c.Id = Guid.NewGuid();
            c.CreatedAt = DateTime.UtcNow;
            _db.Claims.Add(c);
            await _db.SaveChangesAsync();
            return c;
        }

        [Get("plans")]
        [RequiredPermission("Plans", "Read")]
        public async Task<List<Plan>> GetPlans() => await _db.Plans.ToListAsync();
        #endregion
    }
}
