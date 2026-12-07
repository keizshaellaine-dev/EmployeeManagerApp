using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public required string Name { get; set ; }
        public required string Department { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }

        public decimal CalculateAnnualBonus()
        {
            if (Salary < 0)
                throw new ArgumentException("Salary cannot be negative.");

            // Bonus is 10% of the salary
            return Salary * 0.10m;
        }
    }
}