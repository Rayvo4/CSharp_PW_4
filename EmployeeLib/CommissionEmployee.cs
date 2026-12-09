using System;

namespace EmployeeLib
{
    // Працівник зі ставкою та відсотком від продажів
    public class CommissionEmployee : Employee
    {
        private decimal baseSalary;
        private decimal sales;
        private decimal commissionPercent;

        public decimal BaseSalary
        {
            get { return baseSalary; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Ставка не може бути від'ємною");
                baseSalary = value;
            }
        }

        public decimal Sales
        {
            get { return sales; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Обсяг продажів не може бути від'ємним");
                sales = value;
            }
        }

        public decimal CommissionPercent
        {
            get { return commissionPercent; }
            private set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Відсоток має бути в межах від 0 до 100");
                commissionPercent = value;
            }
        }

        public override string PaymentType
        {
            get { return "Відсоткова"; }
        }

        public CommissionEmployee(string name, decimal baseSalary, decimal sales, decimal commissionPercent) : base(name)
        {
            BaseSalary = baseSalary;
            Sales = sales;
            CommissionPercent = commissionPercent;
        }

        public override decimal CalculateSalary()
        {
            return BaseSalary + Sales * CommissionPercent / 100;
        }

        public override string GetDetails()
        {
            return "ставка " + BaseSalary.ToString("F2") + " грн + " + CommissionPercent + "% від " + Sales.ToString("F2") + " грн";
        }
    }
}
