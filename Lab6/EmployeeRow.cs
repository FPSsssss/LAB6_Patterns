using System;
using System.Linq;
using Lab6.Employees;

namespace Lab6
{
    /// <summary>
    /// Строка таблицы сотрудников для отображения в WPF DataGrid.
    /// </summary>
    public sealed class EmployeeRow
    {
        public EmployeeRow(Employee employee)
        {
            Employee = employee;
        }

        /// <summary>Исходный объект сотрудника (с цепочкой декораторов).</summary>
        public Employee Employee { get; private set; }

        public string Name
        {
            get { return Employee.Name; }
        }

        public string Position
        {
            get
            {
                string info = Employee.GetInfo() ?? string.Empty;
                return info
                    .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .FirstOrDefault() ?? string.Empty;
            }
        }

        public string Bank
        {
            get { return Employee.BankService == null ? "—" : Employee.BankService.Name; }
        }

        public double BaseSalary
        {
            get { return Employee.BaseSalary; }
        }

        public double TransferAmount
        {
            get { return Math.Round(Employee.CalculateSalary(), 2); }
        }
    }
}
