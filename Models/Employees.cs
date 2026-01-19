namespace EmployeewithSQL.Models
{
    public class Employees
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Department { get; set; } = string.Empty;
        public int Salary { get; set; }
        public string City { get; set; } = string.Empty;
    }
}
