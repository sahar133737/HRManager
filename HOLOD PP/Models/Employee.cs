using System;

namespace HOLOD_PP.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string Position { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public string PassportSeries { get; set; }
        public string PassportNumber { get; set; }
        public DateTime? PassportIssueDate { get; set; }
        public string PassportIssuedBy { get; set; }
        public string INN { get; set; }
        public string SNILS { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Education { get; set; }
        public string MaritalStatus { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime? HireDate { get; set; }
        public string Status { get; set; } // "Работает", "Уволен", "В отпуске" и т.д.
        public int? ManagerId { get; set; } // ID руководителя подразделения

        public string FullName => $"{LastName} {FirstName} {MiddleName}".Trim();
    }
}
