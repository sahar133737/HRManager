namespace HOLOD_PP.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "Администратор", "Кадровик", "Руководитель", "Бухгалтер"
        public int? EmployeeId { get; set; } // Связь с сотрудником
        public int? DepartmentId { get; set; } // Для руководителей - их подразделение
    }
}
