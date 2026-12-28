namespace Lab6.Banks
{
    /// <summary>
    /// Стратегия расчёта зарплаты через банковский сервис.
    /// </summary>
    public interface IBankService
    {
        /// <summary>Название банковского сервиса.</summary>
        string Name { get; }

        /// <summary>
        /// Рассчитать сумму к перечислению после удержания комиссии банка.
        /// </summary>
        /// <param name="baseSalary">Базовый оклад сотрудника.</param>
        /// <returns>Сумма к перечислению на карту.</returns>
        double CalculateSalary(double baseSalary);
    }
}
