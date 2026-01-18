using System;

namespace HOLOD_PP.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderType { get; set; } // "Прием", "Перевод", "Увольнение", "Отпуск", "Командировка", "Поощрение", "Взыскание"
        public int EmployeeId { get; set; }
        public string Content { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public string CreatedBy { get; set; }
    }
}
