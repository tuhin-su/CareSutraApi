using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/clinical")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class ClinicalCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public ClinicalCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        [Get("prescriptions")]
        [RequiredPermission("Prescriptions", "Read")]
        public async Task<List<Prescription>> GetPrescriptions(Guid? patientId, Guid? facilityId)
        {
            var query = _db.Prescriptions.Include(p => p.Items).AsQueryable();
            if (patientId.HasValue) query = query.Where(p => p.PatientId == patientId);
            if (facilityId.HasValue) query = query.Where(p => p.FacilityId == facilityId);
            return await query.ToListAsync();
        }

        [Post("prescriptions")]
        [RequiredPermission("Prescriptions", "Create")]
        public async Task<Prescription> CreatePrescription(Prescription p)
        {
            p.Id = Guid.NewGuid();
            p.CreatedAt = DateTime.UtcNow;
            if (p.Items != null)
            {
                foreach (var item in p.Items) item.Id = Guid.NewGuid();
            }
            _db.Prescriptions.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }

        [Get("prescriptions/{id}")]
        [RequiredPermission("Prescriptions", "Read")]
        public async Task<object> GetPrescriptionById(Guid id)
        {
            var p = await _db.Prescriptions.Include(p => p.Items).FirstOrDefaultAsync(x => x.Id == id);
            if (p == null) return Results.NotFound();
            return p;
        }
    }
}
