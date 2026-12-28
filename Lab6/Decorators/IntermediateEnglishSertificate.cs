using System;
using Lab6.Employees;

namespace Lab6.Decorators
{
    /// <summary>
    /// Декоратор «Английский язык (Intermediate)»: добавляет в GetInfo()
    /// наименование подтверждающего сертификата и год его получения.
    /// Имя класса соответствует диаграмме задания.
    /// </summary>
    public class IntermediateEnglishSertificate : EmployeeDecorator
    {
        private string examinationTitle;
        private int yearOfSertificate;

        public IntermediateEnglishSertificate(
            Employee employee,
            string examinationTitle,
            int yearOfSertificate)
            : base(employee)
        {
            if (string.IsNullOrWhiteSpace(examinationTitle))
                throw new ArgumentException("Наименование сертификата не может быть пустым.", nameof(examinationTitle));
            if (yearOfSertificate < 1900 || yearOfSertificate > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(yearOfSertificate), "Некорректный год получения сертификата.");

            this.examinationTitle = examinationTitle.Trim();
            this.yearOfSertificate = yearOfSertificate;
        }

        /// <summary>Наименование подтверждающего сертификата.</summary>
        public string ExaminationTitle
        {
            get { return examinationTitle; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Наименование сертификата не может быть пустым.", nameof(value));
                examinationTitle = value.Trim();
            }
        }

        /// <summary>Год получения сертификата.</summary>
        public int YearOfSertificate
        {
            get { return yearOfSertificate; }
            set
            {
                if (value < 1900 || value > DateTime.Now.Year + 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "Некорректный год получения сертификата.");
                yearOfSertificate = value;
            }
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return base.GetInfo() +
                   Environment.NewLine +
                   "Английский язык (Intermediate): сертификат «" + examinationTitle +
                   "», год получения — " + yearOfSertificate;
        }
    }
}
