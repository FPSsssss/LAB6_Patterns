using Lab6.Banks;

namespace Lab6.Employees
{
    /// <summary>
    /// Сотрудник на должности инженера.
    /// Специфическая логика должности будет добавляться позже.
    /// </summary>
    public class Engineer : Employee
    {
        public Engineer(string name, double baseSalary, IBankService bankService)
            : base(name, baseSalary, bankService)
        {
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return "Инженер";
        }
    }
}
