using System;

namespace EmployeeLib
{
    // Працівник з фіксованим місячним окладом
    public class SalariedEmployee : Employee
    {
        private decimal monthlySalary;

        public decimal MonthlySalary
        {
            get { return monthlySalary; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Оклад має бути більшим за нуль");
                monthlySalary = value;
            }
        }

        public override string PaymentType
        {
            get { return "Оклад"; }
        }

        public SalariedEmployee(string name, decimal monthlySalary) : base(name)
        {
            MonthlySalary = monthlySalary;
        }

        public override decimal CalculateSalary()
        {
            return MonthlySalary;
        }

        public override string GetDetails()
        {
            return "оклад " + MonthlySalary.ToString("F2") + " грн";
        }
    }
}
