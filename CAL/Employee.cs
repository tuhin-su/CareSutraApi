using System;

namespace BabyQueen.CAL
{
    public class Employee
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CompanyId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;

        // Navigation Properties
        public Organization? Company { get; set; }
    }
}
