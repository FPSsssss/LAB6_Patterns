using System;

namespace Lab6.Banks
{
    /// <summary>
    /// Стратегия Сбербанка: комиссия 1% от месячной зарплаты.
    /// </summary>
    public class Sberbank : IBankService
    {
        private const double CommissionRate = 0.01;

        /// <inheritdoc />
        public string Name
        {
            get { return "Сбербанк"; }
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
