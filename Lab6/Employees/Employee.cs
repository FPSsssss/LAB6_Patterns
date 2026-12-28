using System;
using Lab6.Banks;

namespace Lab6.Employees
{
    /// <summary>
    /// Базовый класс сотрудника предприятия.
    /// Хранит имя, базовый оклад и текущую стратегию банковского сервиса.
    /// </summary>
    public abstract class Employee
    {
        private string name;
        private double baseSalary;
        private IBankService bankService;

        protected Employee(string name, double baseSalary, IBankService bankService)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));
            if (baseSalary < 0)
                throw new ArgumentOutOfRangeException(nameof(baseSalary), "Оклад не может быть отрицательным.");
            if (bankService == null)
                throw new ArgumentNullException(nameof(bankService));

            // В конструкторе записываем поля напрямую, не вызывая виртуальные
            // свойства: у наследника-декоратора они делегируют оборачиваемому
            // объекту, который ещё не успел установиться.
            this.name = name;
            this.baseSalary = baseSalary;
            this.bankService = bankService;
        }

        /// <summary>ФИО сотрудника.</summary>
        public virtual string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(value));
                name = value.Trim();
            }
        }

        /// <summary>Базовый месячный оклад сотрудника.</summary>
        public virtual double BaseSalary
        {
            get { return baseSalary; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "Оклад не может быть отрицательным.");
                baseSalary = value;
            }
        }

        /// <summary>Банковский сервис (стратегия расчёта зарплаты).</summary>
        public virtual IBankService BankService
        {
            get { return bankService; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value));
                bankService = value;
            }
        }

        /// <summary>
        /// Получить информацию о сотруднике (название должности и добавленные
        /// декораторами характеристики).
        /// </summary>
        public abstract string GetInfo();

        /// <summary>
        /// Рассчитать зарплату к перечислению с помощью текущей стратегии банка.
        /// </summary>
        public virtual double CalculateSalary()
        {
            return bankService.CalculateSalary(baseSalary);
        }
    }
}
