using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using EmployeeLib;

namespace EmployeeLib.Tests
{
    // Unit-тести класу-контейнера та оригінальної функціональності
    [TestClass]
    public class EmployeeRegistryTests
    {
        private EmployeeRegistry registry;
        private Employee salaried;
        private Employee hourly;
        private Employee commission;

        [TestInitialize]
        public void Init()
        {
            registry = new EmployeeRegistry();
            salaried = new SalariedEmployee("Іваненко Олег", 28000);
            hourly = new HourlyEmployee("Петренко Марія", 250, 100);
            commission = new CommissionEmployee("Коваль Андрій", 12000, 150000, 10);
        }

        // Тест 11: додавання збільшує кількість працівників
        [TestMethod]
        public void Add_Employee_IncreasesCount()
        {
            // Act
            registry.Add(salaried);

            // Assert
            Assert.AreEqual(1, registry.Count);
        }

        // Тест 12: додавання null викликає ArgumentNullException
        [TestMethod]
        public void Add_Null_ThrowsArgumentNullException()
        {
            // Act + Assert
            Assert.ThrowsException<ArgumentNullException>(() => registry.Add(null));
        }

        // Тест 13: видалення наявного працівника
        [TestMethod]
        public void Remove_ExistingEmployee_ReturnsTrueAndDecreasesCount()
        {
            // Arrange
            registry.Add(salaried);
            registry.Add(hourly);

            // Act
            bool removed = registry.Remove(salaried);

            // Assert
            Assert.IsTrue(removed);
            Assert.AreEqual(1, registry.Count);
        }

        // Тест 14: видалення відсутнього працівника повертає false
        [TestMethod]
        public void Remove_MissingEmployee_ReturnsFalse()
        {
            // Act
            bool removed = registry.Remove(salaried);

            // Assert
            Assert.IsFalse(removed);
        }

        // Тест 15: індексатор з неіснуючим номером викликає IndexOutOfRangeException
        [TestMethod]
        public void Indexer_InvalidIndex_ThrowsIndexOutOfRangeException()
        {
            // Act + Assert
            Assert.ThrowsException<IndexOutOfRangeException>(() => registry[0]);
        }

        // Тест 16: фонд зарплати — сума зарплат усіх працівників
        [TestMethod]
        public void GetTotalPayroll_ThreeEmployees_ReturnsSum()
        {
            // Arrange
            registry.Add(salaried);
            registry.Add(hourly);
            registry.Add(commission);

            // Act
            decimal actual = registry.GetTotalPayroll();

            // Assert
            Assert.AreEqual(28000m + 25000m + 27000m, actual);
        }

        // Тест 17: середня зарплата трьох працівників
        [TestMethod]
        public void GetAverageSalary_ThreeEmployees_ReturnsAverage()
        {
            // Arrange
            registry.Add(salaried);
            registry.Add(hourly);
            registry.Add(commission);

            // Act
            decimal actual = registry.GetAverageSalary();

            // Assert
            Assert.AreEqual(80000m / 3, actual);
        }

        // Тест 18: середня зарплата порожнього штату дорівнює 0
        [TestMethod]
        public void GetAverageSalary_Empty_ReturnsZero()
        {
            // Act + Assert
            Assert.AreEqual(0m, registry.GetAverageSalary());
        }

        // Тест 19: найбільш оплачуваний працівник
        [TestMethod]
        public void GetHighestPaid_ThreeEmployees_ReturnsSalaried()
        {
            // Arrange
            registry.Add(hourly);
            registry.Add(salaried);
            registry.Add(commission);

            // Act
            Employee actual = registry.GetHighestPaid();

            // Assert
            Assert.AreEqual(salaried, actual);
        }

        // Тест 20: у порожньому штаті найбільш оплачуваного немає
        [TestMethod]
        public void GetHighestPaid_Empty_ReturnsNull()
        {
            // Act + Assert
            Assert.IsNull(registry.GetHighestPaid());
        }

        // Тест 21: сортування за спаданням зарплати
        [TestMethod]
        public void SortBySalaryDescending_ThreeEmployees_OrdersBySalary()
        {
            // Arrange
            registry.Add(hourly);
            registry.Add(commission);
            registry.Add(salaried);

            // Act
            registry.SortBySalaryDescending();

            // Assert
            Assert.AreEqual(salaried, registry[0]);
            Assert.AreEqual(commission, registry[1]);
            Assert.AreEqual(hourly, registry[2]);
        }

        // Тест 22: фільтр за формою оплати
        [TestMethod]
        public void GetByPaymentType_Hourly_ReturnsOnlyHourly()
        {
            // Arrange
            registry.Add(salaried);
            registry.Add(hourly);
            registry.Add(new HourlyEmployee("Сидоренко Ігор", 200, 80));

            // Act
            Employee[] actual = registry.GetByPaymentType("Погодинна");

            // Assert
            Assert.AreEqual(2, actual.Length);
            Assert.AreEqual("Погодинна", actual[0].PaymentType);
            Assert.AreEqual("Погодинна", actual[1].PaymentType);
        }
    }
}
