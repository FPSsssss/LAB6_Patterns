using System;
using Lab6.Banks;
using Lab6.Employees;

namespace Lab6.Decorators
{
    /// <summary>
    /// Базовый декоратор сотрудника. Прозрачно делегирует все свойства
    /// и расчёт зарплаты оборачиваемому объекту Employee, а наследники
    /// дополняют результат GetInfo().
    /// </summary>
    public abstract class EmployeeDecorator : Employee
    {
        protected EmployeeDecorator(Employee employee)
            : base(RequireEmployee(employee).Name,
                   RequireEmployee(employee).BaseSalary,
                   RequireEmployee(employee).BankService)
        {
            Employee = employee;
        }

        private static Employee RequireEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));
            return employee;
        }

        /// <summary>Оборачиваемый сотрудник.</summary>
        public Employee Employee { get; private set; }

        /// <inheritdoc />
        public override string Name
        {
            get { return Employee.Name; }
            set { Employee.Name = value; }
        }

        /// <inheritdoc />
        public override double BaseSalary
        {
            get { return Employee.BaseSalary; }
            set { Employee.BaseSalary = value; }
        }

        /// <inheritdoc />
        public override IBankService BankService
        {
            get { return Employee.BankService; }
            set { Employee.BankService = value; }
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return Employee.GetInfo();
        }

        /// <inheritdoc />
        public override double CalculateSalary()
        {
            return Employee.CalculateSalary();
        }
    }
}
