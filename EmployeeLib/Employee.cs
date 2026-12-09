using System;

namespace EmployeeLib
{
    // Абстрактний базовий клас: працівник з певною формою нарахування зарплати
    public abstract class Employee
    {
        private string name;

        // ПІБ працівника
        public string Name
        {
            get { return name; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ПІБ працівника не може бути порожнім");
                name = value.Trim();
            }
        }

        // Назва форми нарахування зарплати (визначає кожен похідний клас)
        public abstract string PaymentType { get; }

        protected Employee(string name)
        {
            Name = name;
        }

        // Нарахування місячної зарплати (визначає кожен похідний клас)
        public abstract decimal CalculateSalary();

        // Опис параметрів нарахування (визначає кожен похідний клас)
        public abstract string GetDetails();

        public override string ToString()
        {
            return Name + " (" + PaymentType + "): " + CalculateSalary().ToString("F2") + " грн";
        }
    }
}
