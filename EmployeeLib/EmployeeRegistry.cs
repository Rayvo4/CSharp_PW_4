using System;
using System.Collections.Generic;

namespace EmployeeLib
{
    // Клас-контейнер: штат працівників підприємства
    public class EmployeeRegistry
    {
        private readonly List<Employee> employees = new List<Employee>();

        // Кількість працівників
        public int Count
        {
            get { return employees.Count; }
        }

        // Працівник за номером у списку
        public Employee this[int index]
        {
            get
            {
                if (index < 0 || index >= employees.Count)
                    throw new IndexOutOfRangeException("Працівника з таким номером немає");
                return employees[index];
            }
        }

        public void Add(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            employees.Add(employee);
        }

        // Видалення працівника; повертає false, якщо його немає в штаті
        public bool Remove(Employee employee)
        {
            return employees.Remove(employee);
        }

        // Копія списку всіх працівників (зовнішній код не може змінити штат напряму)
        public Employee[] GetAll()
        {
            return employees.ToArray();
        }

        // ===== Оригінальна функціональність =====

        // Працівники з вказаною формою оплати
        public Employee[] GetByPaymentType(string paymentType)
        {
            List<Employee> result = new List<Employee>();
            foreach (Employee employee in employees)
                if (employee.PaymentType == paymentType)
                    result.Add(employee);
            return result.ToArray();
        }

        // Загальний фонд заробітної плати
        public decimal GetTotalPayroll()
        {
            decimal total = 0;
            foreach (Employee employee in employees)
                total += employee.CalculateSalary();
            return total;
        }

        // Середня зарплата (0, якщо штат порожній)
        public decimal GetAverageSalary()
        {
            if (employees.Count == 0)
                return 0;
            return GetTotalPayroll() / employees.Count;
        }

        // Найбільш оплачуваний працівник (null, якщо штат порожній)
        public Employee GetHighestPaid()
        {
            Employee best = null;
            foreach (Employee employee in employees)
                if (best == null || employee.CalculateSalary() > best.CalculateSalary())
                    best = employee;
            return best;
        }

        // Сортування штату за зарплатою від більшої до меншої
        public void SortBySalaryDescending()
        {
            employees.Sort((a, b) => b.CalculateSalary().CompareTo(a.CalculateSalary()));
        }
    }
}
