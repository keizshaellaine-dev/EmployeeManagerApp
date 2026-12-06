using NUnit.Framework;
using EmployeeManagerApp.Models;

namespace EmployeeManagerApp.Tests
{
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercentBonus()
        {
            // Arrange
            var employee = new Employee
            {
                Id = 1,
                Name = "Alice",
                Department = "Engineering",
                Salary = 50000m
            };

            // Act
            decimal bonus = employee.CalculateAnnualBonus();

            // Assert
            Assert.That(bonus, Is.EqualTo(5000m));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            // Arrange
            var employee = new Employee
            {
                Id = 2,
                Name = "Bob",
                Department = "HR",
                Salary = -1000m
            };

            // Act & Assert
            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());
        }
    }
}