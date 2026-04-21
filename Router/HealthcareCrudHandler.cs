using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/healthcare")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class HealthcareCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public HealthcareCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        #region Patients CRUD
        [Get("patients")]
        [RequiredPermission("Patients", "Read")]
        public async Task<List<Patient>> GetPatients() => await _db.Patients.ToListAsync();

        [Post("patients")]
        [RequiredPermission("Patients", "Create")]
        public async Task<Patient> CreatePatient(Patient p)
        {
            p.Id = Guid.NewGuid();
            p.CreatedAt = DateTime.UtcNow;
            _db.Patients.Add(p);
            await _db.SaveChangesAsync();
            return p;
        }

        [Put("patients/{id}")]
        [RequiredPermission("Patients", "Update")]
        public async Task<object> UpdatePatient(Guid id, Patient p)
        {
            var existing = await _db.Patients.FindAsync(id);
            if (existing == null) return Results.NotFound();
            existing.Name = p.Name;
            existing.Phone = p.Phone;
            existing.Gender = p.Gender;
            existing.Dob = p.Dob;
            existing.Address = p.Address;
            existing.BloodGroup = p.BloodGroup;
            await _db.SaveChangesAsync();
            return existing;
        }
        #endregion

        #region Doctors CRUD
        [Get("doctors")]
        [RequiredPermission("Doctors", "Read")]
        public async Task<List<Doctor>> GetDoctors() => await _db.Doctors.ToListAsync();

        [Post("doctors")]
        [RequiredPermission("Doctors", "Create")]
        public async Task<Doctor> CreateDoctor(Doctor d)
        {
            d.Id = Guid.NewGuid();
            _db.Doctors.Add(d);
            await _db.SaveChangesAsync();
            return d;
        }
        #endregion

        #region Appointments CRUD
        [Get("appointments")]
        [RequiredPermission("Appointments", "Read")]
        public async Task<List<Appointment>> GetAppointments(Guid? facilityId)
        {
            if (facilityId.HasValue)
                return await _db.Appointments.Where(a => a.FacilityId == facilityId).ToListAsync();
            return await _db.Appointments.ToListAsync();
        }

        [Post("appointments")]
        [RequiredPermission("Appointments", "Create")]
        public async Task<Appointment> CreateAppointment(Appointment a)
        {
            a.Id = Guid.NewGuid();
            a.CreatedAt = DateTime.UtcNow;
            _db.Appointments.Add(a);
            await _db.SaveChangesAsync();
            return a;
        }

        [Put("appointments/{id}")]
        [RequiredPermission("Appointments", "Update")]
        public async Task<object> UpdateAppointmentStatus(Guid id, string status)
        {
            var appt = await _db.Appointments.FindAsync(id);
            if (appt == null) return Results.NotFound();
            appt.Status = status;
            await _db.SaveChangesAsync();
            return appt;
        }
        #endregion
    }
}
