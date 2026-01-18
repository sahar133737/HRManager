using System;

namespace HOLOD_PP.Models
{
    public class Vacation
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysCount { get; set; }
        public string VacationType { get; set; } // "Основной", "Дополнительный"
        public string Status { get; set; } // "Запланирован", "Утвержден", "Использован"
        public string Notes { get; set; }
    }
}
