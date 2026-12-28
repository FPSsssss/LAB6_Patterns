using System;

namespace Lab6.Banks
{
    /// <summary>
    /// Стратегия Газпромбанка: комиссия 1,5% от месячной зарплаты.
    /// </summary>
    public class Gazprombank : IBankService
    {
        private const double CommissionRate = 0.015;

        /// <inheritdoc />
        public string Name
        {
            get { return "Газпромбанк"; }
        }

        /// <inheritdoc />
        public double CalculateSalary(double baseSalary)
        {
            if (baseSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(baseSalary), "Оклад не может быть отрицательным.");

            return baseSalary * (1.0 - CommissionRate);
        }
    }
}
