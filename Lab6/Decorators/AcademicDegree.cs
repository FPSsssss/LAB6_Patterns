using System;
using Lab6.Employees;

namespace Lab6.Decorators
{
    /// <summary>
    /// Декоратор «Учёная степень»: добавляет в GetInfo() область наук,
    /// тему диссертационной работы и год защиты.
    /// </summary>
    public class AcademicDegree : EmployeeDecorator
    {
        private string dissertationTitle;
        private int year;
        private string scienceArea;

        public AcademicDegree(
            Employee employee,
            string scienceArea,
            string dissertationTitle,
            int year)
            : base(employee)
        {
            if (string.IsNullOrWhiteSpace(scienceArea))
                throw new ArgumentException("Область наук не может быть пустой.", nameof(scienceArea));
            if (string.IsNullOrWhiteSpace(dissertationTitle))
                throw new ArgumentException("Тема диссертации не может быть пустой.", nameof(dissertationTitle));
            if (year < 1900 || year > DateTime.Now.Year + 1)
                throw new ArgumentOutOfRangeException(nameof(year), "Некорректный год защиты диссертации.");

            this.scienceArea = scienceArea.Trim();
            this.dissertationTitle = dissertationTitle.Trim();
            this.year = year;
        }

        /// <summary>Тема диссертационной работы.</summary>
        public string DissertationTitle
        {
            get { return dissertationTitle; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Тема диссертации не может быть пустой.", nameof(value));
                dissertationTitle = value.Trim();
            }
        }

        /// <summary>Год защиты диссертации.</summary>
        public int Year
        {
            get { return year; }
            set
            {
                if (value < 1900 || value > DateTime.Now.Year + 1)
                    throw new ArgumentOutOfRangeException(nameof(value), "Некорректный год защиты диссертации.");
                year = value;
            }
        }

        /// <summary>Область наук.</summary>
        public string ScienceArea
        {
            get { return scienceArea; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Область наук не может быть пустой.", nameof(value));
                scienceArea = value.Trim();
            }
        }

        /// <inheritdoc />
        public override string GetInfo()
        {
            return base.GetInfo() +
                   Environment.NewLine +
                   "Учёная степень: область наук — " + scienceArea +
                   ", тема диссертации — «" + dissertationTitle + "»" +
                   ", год защиты — " + year;
        }
    }
}
