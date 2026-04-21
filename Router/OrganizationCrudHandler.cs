using BabyQueen.CAL;
using BabyQueen.DAL;
using BabyQueen.Infrastructure;
using BabyQueen.Middleware;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.Router
{
    [Path("/organizations")]
    [UseMiddleware(typeof(AuthGuard))]
    [UseMiddleware(typeof(PermissionGuard))]
    public class OrganizationCrudHandler : RestHandler
    {
        private readonly AppDbContext _db;

        public OrganizationCrudHandler(AppDbContext db)
        {
            _db = db;
        }

        #region Organizations CRUD
        
        [Get("")]
        [RequiredPermission("Organizations", "Read")]
        public async Task<List<Organization>> GetAll()
        {
            return await _db.Organizations.ToListAsync();
        }

        [Get("{id}")]
        [RequiredPermission("Organizations", "Read")]
        public async Task<object> GetById(Guid id)
        {
            var org = await _db.Organizations.FindAsync(id);
            if (org == null) return Results.NotFound();
            return org;
        }

        [Post("")]
        [RequiredPermission("Organizations", "Create")]
        public async Task<Organization> Create(Organization org)
        {
            org.Id = Guid.NewGuid();
            org.CreatedAt = DateTime.UtcNow;
            _db.Organizations.Add(org);
            await _db.SaveChangesAsync();
            return org;
        }

        [Put("{id}")]
        [RequiredPermission("Organizations", "Update")]
        public async Task<object> Update(Guid id, Organization org)
        {
            var existing = await _db.Organizations.FindAsync(id);
            if (existing == null) return Results.NotFound();

            existing.Name = org.Name;
            existing.Type = org.Type;
            existing.ParentId = org.ParentId;
            existing.RegistrationNumber = org.RegistrationNumber;
            existing.Address = org.Address;
            existing.City = org.City;
            existing.State = org.State;
            existing.Phone = org.Phone;
            existing.Email = org.Email;
            existing.IsActive = org.IsActive;

            await _db.SaveChangesAsync();
            return existing;
        }

        [Delete("{id}")]
        [RequiredPermission("Organizations", "Delete")]
        public async Task<object> Delete(Guid id)
        {
            var org = await _db.Organizations.FindAsync(id);
            if (org == null) return Results.NotFound();
            
            _db.Organizations.Remove(org);
            await _db.SaveChangesAsync();
            return new { Message = "Deleted successfully" };
        }

        #endregion

        #region UserOrganizations CRUD

        [Get("users")]
        [RequiredPermission("Organizations", "Manage")]
        public async Task<List<UserOrganization>> GetAllUserOrgs()
        {
            return await _db.UserOrganizations.ToListAsync();
        }

        [Post("users")]
        [RequiredPermission("Organizations", "Manage")]
        public async Task<UserOrganization> AssignUser(UserOrganization uo)
        {
            uo.Id = Guid.NewGuid();
            _db.UserOrganizations.Add(uo);
            await _db.SaveChangesAsync();
            return uo;
        }

        [Delete("users/{id}")]
        [RequiredPermission("Organizations", "Manage")]
        public async Task<object> UnassignUser(Guid id)
        {
            var uo = await _db.UserOrganizations.FindAsync(id);
            if (uo == null) return Results.NotFound();
            _db.UserOrganizations.Remove(uo);
            await _db.SaveChangesAsync();
            return new { Message = "User unassigned successfully" };
        }

        #endregion

        #region Employees CRUD

        [Get("employees")]
        [RequiredPermission("Employees", "Read")]
        public async Task<List<Employee>> GetAllEmployees(Guid? companyId)
        {
            if (companyId.HasValue)
                return await _db.Employees.Where(e => e.CompanyId == companyId).ToListAsync();
            return await _db.Employees.ToListAsync();
        }

        [Post("employees")]
        [RequiredPermission("Employees", "Create")]
        public async Task<Employee> CreateEmployee(Employee emp)
        {
            emp.Id = Guid.NewGuid();
            _db.Employees.Add(emp);
            await _db.SaveChangesAsync();
            return emp;
        }

        [Delete("employees/{id}")]
        [RequiredPermission("Employees", "Delete")]
        public async Task<object> DeleteEmployee(Guid id)
        {
            var emp = await _db.Employees.FindAsync(id);
            if (emp == null) return Results.NotFound();
            _db.Employees.Remove(emp);
            await _db.SaveChangesAsync();
            return new { Message = "Employee deleted successfully" };
        }

        #endregion
    }
}
