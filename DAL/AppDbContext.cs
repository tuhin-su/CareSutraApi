using BabyQueen.CAL;
using Microsoft.EntityFrameworkCore;

namespace BabyQueen.DAL
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Core Identity
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<UserPermission> UserPermissions { get; set; }

        // Organization Hierarchy
        public DbSet<Organization> Organizations { get; set; }
        public DbSet<UserOrganization> UserOrganizations { get; set; }
        public DbSet<Employee> Employees { get; set; }

        // Healthcare
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        // Clinical
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<PrescriptionItem> PrescriptionItems { get; set; }

        // Finance
        public DbSet<Bill> Bills { get; set; }
        public DbSet<BillItem> BillItems { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleItem> SaleItems { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<Plan> Plans { get; set; }

        // Inventory
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Inventory> Inventories { get; set; }

        // System
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // organizations
            modelBuilder.Entity<Organization>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Parent)
                    .WithMany(p => p.SubOrganizations)
                    .HasForeignKey(d => d.ParentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // users
            modelBuilder.Entity<User>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // roles
            modelBuilder.Entity<Role>(entity => {
                entity.HasKey(e => e.Id);
            });

            // permissions
            modelBuilder.Entity<Permission>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Name).IsUnique();
            });

            // role_permissions
            modelBuilder.Entity<RolePermission>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Role).WithMany().HasForeignKey(d => d.RoleId);
                entity.HasOne(d => d.Permission).WithMany().HasForeignKey(d => d.PermissionId);
            });

            // user_organizations
            modelBuilder.Entity<UserOrganization>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.UserId);
                entity.HasOne(d => d.Organization).WithMany().HasForeignKey(d => d.OrganizationId);
                entity.HasOne(d => d.Role).WithMany().HasForeignKey(d => d.RoleId);
            });

            // user_permissions
            modelBuilder.Entity<UserPermission>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.UserId);
                entity.HasOne(d => d.Permission).WithMany().HasForeignKey(d => d.PermissionId);
            });

            // doctors
            modelBuilder.Entity<Doctor>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.UserId);
            });

            // patients
            modelBuilder.Entity<Patient>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Phone);
            });

            // appointments
            modelBuilder.Entity<Appointment>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Facility).WithMany().HasForeignKey(d => d.FacilityId);
                entity.HasOne(d => d.Doctor).WithMany().HasForeignKey(d => d.DoctorId);
                entity.HasOne(d => d.Patient).WithMany().HasForeignKey(d => d.PatientId);
            });

            // prescriptions
            modelBuilder.Entity<Prescription>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Appointment).WithMany().HasForeignKey(d => d.AppointmentId);
                entity.HasOne(d => d.Facility).WithMany().HasForeignKey(d => d.FacilityId);
                entity.HasOne(d => d.Doctor).WithMany().HasForeignKey(d => d.DoctorId);
                entity.HasOne(d => d.Patient).WithMany().HasForeignKey(d => d.PatientId);
            });

            // prescription_items
            modelBuilder.Entity<PrescriptionItem>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Prescription).WithMany(p => p.Items).HasForeignKey(d => d.PrescriptionId);
            });

            // bills
            modelBuilder.Entity<Bill>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Facility).WithMany().HasForeignKey(d => d.FacilityId);
                entity.HasOne(d => d.Patient).WithMany().HasForeignKey(d => d.PatientId);
                entity.HasOne(d => d.Appointment).WithMany().HasForeignKey(d => d.AppointmentId);
            });

            // bill_items
            modelBuilder.Entity<BillItem>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Bill).WithMany(p => p.Items).HasForeignKey(d => d.BillId);
            });

            // medicines
            modelBuilder.Entity<Medicine>(entity => {
                entity.HasKey(e => e.Id);
            });

            // inventory
            modelBuilder.Entity<Inventory>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Facility).WithMany().HasForeignKey(d => d.FacilityId);
                entity.HasOne(d => d.Medicine).WithMany().HasForeignKey(d => d.MedicineId);
            });

            // sales
            modelBuilder.Entity<Sale>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Facility).WithMany().HasForeignKey(d => d.FacilityId);
                entity.HasOne(d => d.Patient).WithMany().HasForeignKey(d => d.PatientId);
                entity.HasOne(d => d.Prescription).WithMany().HasForeignKey(d => d.PrescriptionId);
            });

            // sale_items
            modelBuilder.Entity<SaleItem>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Sale).WithMany(p => p.Items).HasForeignKey(d => d.SaleId);
                entity.HasOne(d => d.Medicine).WithMany().HasForeignKey(d => d.MedicineId);
            });

            // employees
            modelBuilder.Entity<Employee>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
            });

            // plans
            modelBuilder.Entity<Plan>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
            });

            // claims
            modelBuilder.Entity<Claim>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.Patient).WithMany().HasForeignKey(d => d.PatientId);
                entity.HasOne(d => d.Company).WithMany().HasForeignKey(d => d.CompanyId);
                entity.HasOne(d => d.Bill).WithMany().HasForeignKey(d => d.BillId);
            });

            // notifications
            modelBuilder.Entity<Notification>(entity => {
                entity.HasKey(e => e.Id);
                entity.HasOne(d => d.User).WithMany().HasForeignKey(d => d.UserId);
            });
        }
    }
}
