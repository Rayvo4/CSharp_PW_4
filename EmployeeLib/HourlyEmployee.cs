using System;

namespace EmployeeLib
{
    // Працівник з погодинною оплатою; понаднормові години оплачуються в 1,5 раза дорожче
    public class HourlyEmployee : Employee
    {
        // Норма годин на місяць та коефіцієнт понаднормових
        public const decimal NormHours = 160;
        public const decimal OvertimeRate = 1.5m;

        private decimal hourlyRate;
        private decimal hoursWorked;

        public decimal HourlyRate
        {
            get { return hourlyRate; }
            private set
            {
                if (value <= 0)
                    throw new ArgumentException("Погодинна ставка має бути більшою за нуль");
                hourlyRate = value;
            }
        }

        public decimal HoursWorked
        {
            get { return hoursWorked; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Кількість годин не може бути від'ємною");
                hoursWorked = value;
            }
        }

        public override string PaymentType
        {
            get { return "Погодинна"; }
        }

        public HourlyEmployee(string name, decimal hourlyRate, decimal hoursWorked) : base(name)
        {
            HourlyRate = hourlyRate;
            HoursWorked = hoursWorked;
        }

        public override decimal CalculateSalary()
        {
            if (HoursWorked <= NormHours)
                return HoursWorked * HourlyRate;
            decimal overtime = HoursWorked - NormHours;
            return NormHours * HourlyRate + overtime * HourlyRate * OvertimeRate;
        }

        public override string GetDetails()
        {
            return HourlyRate.ToString("F2") + " грн/год × " + HoursWorked + " год";
        }
    }
}
