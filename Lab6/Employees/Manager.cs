using Lab6.Banks;

namespace Lab6.Employees
{
    /// <summary>
    /// Сотрудник на должности менеджера.
    /// Специфическая логика должности будет добавляться позже.
    /// </summary>
    public class Manager : Employee
    {
        public Manager(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return "Менеджер";
        }
    }
}
