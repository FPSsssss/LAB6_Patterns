using Lab6.Banks;

namespace Lab6.Employees
{
    /// <summary>
    /// Сотрудник на должности научного сотрудника.
    /// Специфическая логика должности будет добавляться позже.
    /// </summary>
    public class Scientist : Employee
    {
        public Scientist(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return "Учёный";
        }
    }
}
