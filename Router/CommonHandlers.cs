using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/identity")]
    [UseMiddleware(typeof(AuthGuard))]
    public class IdentityCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public IdentityCrudHandler(AppDbContext db) => _db = db;

        [Get("users")]
        public async Task<List<User>> GetUsers() => await _db.Users.ToListAsync();

        [Get("roles")]
        public async Task<List<Role>> GetRoles() => await _db.Roles.ToListAsync();

        [Get("permissions")]
        public async Task<List<Permission>> GetPermissions() => await _db.Permissions.ToListAsync();
    }

    [Path("/organizations")]
    [UseMiddleware(typeof(AuthGuard))]
    public class OrganizationCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public OrganizationCrudHandler(AppDbContext db) => _db = db;

        [Get("")]
        public async Task<List<Organization>> GetAll() => await _db.Organizations.ToListAsync();

        [Post("")]
        public async Task<Organization> Create(Organization org)
        {
            org.Id = Guid.NewGuid();
            org.CreatedAt = DateTime.UtcNow;
            _db.Organizations.Add(org);
            await _db.SaveChangesAsync();
            return org;
        }

        [Get("employees")]
        public async Task<List<Employee>> GetEmployees() => await _db.Employees.ToListAsync();
    }

    [Path("/healthcare")]
    [UseMiddleware(typeof(AuthGuard))]
    public class HealthcareCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;
        public HealthcareCrudHandler(AppDbContext db) => _db = db;

        [Get("patients")]
        public async Task<List<Patient>> GetPatients() => await _db.Patients.ToListAsync();

        [Post("patients")]
        public async Task<Patient> CreatePatient(Patient patient)
        {
            patient.Id = Guid.NewGuid();
            patient.CreatedAt = DateTime.UtcNow;
            _db.Patients.Add(patient);
            await _db.SaveChangesAsync();
            return patient;
        }

        [Get("doctors")]
        public async Task<List<Doctor>> GetDoctors() => await _db.Doctors.ToListAsync();

        [Get("appointments")]
        public async Task<List<Appointment>> GetAppointments() => await _db.Appointments.ToListAsync();
    }
}
