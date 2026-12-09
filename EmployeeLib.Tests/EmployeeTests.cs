using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeeLib;

namespace EmployeeLib.Tests
{
    // Unit-тести ієрархії працівників
    [TestClass]
    public class EmployeeTests
    {
        // Тест 1: працівник на окладі отримує оклад
        [TestMethod]
        public void SalariedEmployee_CalculateSalary_ReturnsMonthlySalary()
        {
            // Arrange
            Employee employee = new SalariedEmployee("Іваненко Олег", 28000);

            // Act
            decimal actual = employee.CalculateSalary();

            // Assert
            Assert.AreEqual(28000m, actual);
        }

        // Тест 2: погодинник у межах норми: ставка × години
        [TestMethod]
        public void HourlyEmployee_WithinNorm_ReturnsRateTimesHours()
        {
            // Arrange
            Employee employee = new HourlyEmployee("Петренко Марія", 250, 100);

            // Act
            decimal actual = employee.CalculateSalary();

            // Assert
            Assert.AreEqual(25000m, actual);
        }

        // Тест 3: понаднормові години (понад 160) оплачуються з коефіцієнтом 1,5
        [TestMethod]
        public void HourlyEmployee_WithOvertime_PaysOvertimeAt150Percent()
        {
            // Arrange
            Employee employee = new HourlyEmployee("Петренко Марія", 250, 172);
            decimal expected = 160 * 250m + 12 * 250m * 1.5m;

            // Act
            decimal actual = employee.CalculateSalary();

            // Assert
            Assert.AreEqual(expected, actual);
        }

        // Тест 4: відсоткова оплата: ставка + відсоток від продажів
        [TestMethod]
        public void CommissionEmployee_CalculateSalary_ReturnsBasePlusCommission()
        {
            // Arrange
            Employee employee = new CommissionEmployee("Коваль Андрій", 12000, 150000, 10);

            // Act
            decimal actual = employee.CalculateSalary();

            // Assert
            Assert.AreEqual(27000m, actual);
        }

        // Тест 5: кожен похідний клас повертає власну форму оплати
        [TestMethod]
        public void PaymentType_DerivedClasses_ReturnOwnType()
        {
            // Arrange
            Employee[] employees =
            {
                new SalariedEmployee("А", 1),
                new HourlyEmployee("Б", 1, 1),
                new CommissionEmployee("В", 1, 1, 1)
            };

            // Act + Assert
            Assert.AreEqual("Оклад", employees[0].PaymentType);
            Assert.AreEqual("Погодинна", employees[1].PaymentType);
            Assert.AreEqual("Відсоткова", employees[2].PaymentType);
        }

        // Тест 6: порожнє ПІБ викликає ArgumentException
        [TestMethod]
        public void Constructor_EmptyName_ThrowsArgumentException()
        {
            // Act + Assert
            Assert.ThrowsException<ArgumentException>(() => new SalariedEmployee("  ", 1000));
        }

        // Тест 7: нульовий оклад викликає ArgumentException
        [TestMethod]
        public void SalariedEmployee_ZeroSalary_ThrowsArgumentException()
        {
            // Act + Assert
            Assert.ThrowsException<ArgumentException>(() => new SalariedEmployee("Іваненко Олег", 0));
        }

        // Тест 8: від'ємна кількість годин викликає ArgumentException
        [TestMethod]
        public void HourlyEmployee_NegativeHours_ThrowsArgumentException()
        {
            // Act + Assert
            Assert.ThrowsException<ArgumentException>(() => new HourlyEmployee("Петренко Марія", 250, -1));
        }

        // Тест 9: відсоток понад 100 викликає ArgumentException
        [TestMethod]
        public void CommissionEmployee_PercentAbove100_ThrowsArgumentException()
        {
            // Act + Assert
            Assert.ThrowsException<ArgumentException>(() => new CommissionEmployee("Коваль Андрій", 1000, 1000, 101));
        }

        // Тест 10: ПІБ зберігається без зайвих пробілів
        [TestMethod]
        public void Name_WithSpaces_IsTrimmed()
        {
            // Arrange
            Employee employee = new SalariedEmployee("  Іваненко Олег  ", 1000);

            // Act + Assert
            Assert.AreEqual("Іваненко Олег", employee.Name);
        }
    }
}
