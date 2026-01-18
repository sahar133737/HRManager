using System;

namespace HOLOD_PP.Models
{
    public class WorkTimeRecord
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public string AttendanceStatus { get; set; } // "Явка", "Неявка", "Больничный", "Отпуск"
        public int? HoursWorked { get; set; }
        public int? OvertimeHours { get; set; }
        public string Notes { get; set; }
    }
}
