using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Lab6.Banks;
using Lab6.Decorators;
using Lab6.Employees;

namespace Lab6
{
    /// <summary>
    /// Главное окно приложения. Демонстрирует:
    /// - Decorator: добавление сотруднику характеристик (английский, учёная степень);
    /// - Strategy: смену банковского сервиса для расчёта зарплаты на лету.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IBankService sberbank = new Sberbank();
        private readonly IBankService gazprombank = new Gazprombank();
        private readonly List<Employee> employees = new List<Employee>();

        private Employee selectedEmployee;
        private bool updatingSelection;

        public MainWindow()
        {
            InitializeComponent();
            SeedDemoData();
            RefreshEmployees(null);
            StatusTextBlock.Text = "Добавьте сотрудника или выберите существующего, чтобы изменить его характеристики.";
        }

        private void SeedDemoData()
        {
            employees.Add(new Engineer("Петров Иван Сергеевич", 90000, sberbank));
            employees.Add(new Manager("Смирнова Мария Алексеевна", 120000, gazprombank));
            employees.Add(new AcademicDegree(
                new Scientist("Иванов Алексей Дмитриевич", 100000, sberbank),
                "Технические науки",
                "Алгоритмы оптимизации распределённых вычислений",
                2021));
            employees.Add(new IntermediateEnglishSertificate(
                new Engineer("Кузнецова Ольга Павловна", 85000, gazprombank),
                "Cambridge English: First (FCE)",
                2023));
        }

        private IBankService GetBank(int selectedIndex)
        {
            return selectedIndex == 1 ? gazprombank : sberbank;
        }

        private void RefreshEmployees(Employee employeeToSelect)
        {
            updatingSelection = true;

            List<EmployeeRow> rows = employees.Select(employee => new EmployeeRow(employee)).ToList();
            EmployeesGrid.ItemsSource = rows;

            EmployeeRow target = employeeToSelect == null
                ? null
                : rows.FirstOrDefault(row => ReferenceEquals(row.Employee, employeeToSelect));

            if (target == null && rows.Count > 0)
                target = rows[0];

            EmployeesGrid.SelectedItem = target;
            selectedEmployee = target == null ? null : target.Employee;

            updatingSelection = false;
            UpdateDetails();
        }

        private void EmployeesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updatingSelection)
                return;

            EmployeeRow row = EmployeesGrid.SelectedItem as EmployeeRow;
            selectedEmployee = row == null ? null : row.Employee;
            UpdateDetails();
        }

        private void UpdateDetails()
        {
            if (selectedEmployee == null)
            {
                DetailsTextBlock.Text = "Сотрудник не выбран.";
                SelectedBankComboBox.IsEnabled = false;
                return;
            }

            SelectedBankComboBox.IsEnabled = true;

            updatingSelection = true;
            SelectedBankComboBox.SelectedIndex = selectedEmployee.BankService is Gazprombank ? 1 : 0;
            updatingSelection = false;

            double baseSalary = selectedEmployee.BaseSalary;
            double transfer = selectedEmployee.CalculateSalary();
            double commission = baseSalary > 0 ? (1.0 - transfer / baseSalary) * 100.0 : 0.0;

            StringBuilder builder = new StringBuilder();
            builder.AppendLine(selectedEmployee.GetInfo());
            builder.AppendLine();
            builder.AppendLine("Банк: " + selectedEmployee.BankService.Name +
                               " (комиссия " + commission.ToString("0.##", CultureInfo.CurrentCulture) + "%)");
            builder.AppendLine("Базовый оклад: " + baseSalary.ToString("N2", CultureInfo.CurrentCulture) + " руб.");
            builder.AppendLine("К перечислению: " + transfer.ToString("N2", CultureInfo.CurrentCulture) + " руб.");

            DetailsTextBlock.Text = builder.ToString();
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            string name = (NameTextBox.Text ?? string.Empty).Trim();
            if (name.Length == 0)
            {
                ShowError("Введите ФИО сотрудника.");
                NameTextBox.Focus();
                return;
            }

            double baseSalary;
            if (!TryParsePositiveDouble(BaseSalaryTextBox.Text, out baseSalary))
            {
                ShowError("Базовый оклад должен быть положительным числом.");
                BaseSalaryTextBox.Focus();
                return;
            }

            IBankService bank = GetBank(BankComboBox.SelectedIndex);
            Employee employee;

            switch (PositionComboBox.SelectedIndex)
            {
                case 1:
                    employee = new Manager(name, baseSalary, bank);
                    break;
                case 2:
                    employee = new Scientist(name, baseSalary, bank);
                    break;
                default:
                    employee = new Engineer(name, baseSalary, bank);
                    break;
            }

            employees.Add(employee);
            NameTextBox.Clear();
            RefreshEmployees(employee);
            StatusTextBlock.Text = "Добавлен сотрудник: " + name + " (" + employee.GetInfo() + ").";
        }

        private void AddEnglish_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee == null)
            {
                ShowError("Сначала выберите сотрудника в таблице.");
                return;
            }

            string title = (CertificateTitleTextBox.Text ?? string.Empty).Trim();
            if (title.Length == 0)
            {
                ShowError("Введите наименование сертификата.");
                CertificateTitleTextBox.Focus();
                return;
            }

            int year;
            if (!TryParseYear(CertificateYearTextBox.Text, out year))
            {
                ShowError("Укажите корректный год получения сертификата (например, 2024).");
                CertificateYearTextBox.Focus();
                return;
            }

            int index = employees.IndexOf(selectedEmployee);
            Employee decorated = new IntermediateEnglishSertificate(selectedEmployee, title, year);
            employees[index] = decorated;
            selectedEmployee = decorated;

            RefreshEmployees(decorated);
            StatusTextBlock.Text = "Сотруднику " + decorated.Name +
                                   " добавлен английский язык (Intermediate): «" + title + "», " + year + " г.";
        }

        private void AddDegree_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee == null)
            {
                ShowError("Сначала выберите сотрудника в таблице.");
                return;
            }

            string scienceArea = (ScienceAreaTextBox.Text ?? string.Empty).Trim();
            if (scienceArea.Length == 0)
            {
                ShowError("Введите область наук.");
                ScienceAreaTextBox.Focus();
                return;
            }

            string dissertationTitle = (DissertationTitleTextBox.Text ?? string.Empty).Trim();
            if (dissertationTitle.Length == 0)
            {
                ShowError("Введите тему диссертационной работы.");
                DissertationTitleTextBox.Focus();
                return;
            }

            int year;
            if (!TryParseYear(DegreeYearTextBox.Text, out year))
            {
                ShowError("Укажите корректный год защиты диссертации (например, 2022).");
                DegreeYearTextBox.Focus();
                return;
            }

            int index = employees.IndexOf(selectedEmployee);
            Employee decorated = new AcademicDegree(selectedEmployee, scienceArea, dissertationTitle, year);
            employees[index] = decorated;
            selectedEmployee = decorated;

            RefreshEmployees(decorated);
            StatusTextBlock.Text = "Сотруднику " + decorated.Name +
                                   " добавлена учёная степень: " + scienceArea + ", " + year + " г.";
        }

        private void SelectedBankComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (updatingSelection || selectedEmployee == null)
                return;

            IBankService bank = GetBank(SelectedBankComboBox.SelectedIndex);
            if (ReferenceEquals(selectedEmployee.BankService, bank))
                return;

            selectedEmployee.BankService = bank;
            RefreshEmployees(selectedEmployee);
            StatusTextBlock.Text = "Сотрудник " + selectedEmployee.Name +
                                   " переведён на обслуживание в «" + bank.Name + "». Сумма к перечислению пересчитана.";
        }

        private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
        {
            if (selectedEmployee == null)
            {
                ShowError("Сначала выберите сотрудника в таблице.");
                return;
            }

            MessageBoxResult answer = MessageBox.Show(
                this,
                "Удалить сотрудника «" + selectedEmployee.Name + "»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (answer != MessageBoxResult.Yes)
                return;

            string name = selectedEmployee.Name;
            int index = employees.IndexOf(selectedEmployee);
            employees.RemoveAt(index);
            selectedEmployee = null;
            RefreshEmployees(null);
            StatusTextBlock.Text = "Сотрудник " + name + " удалён.";
        }

        private void ShowError(string message)
        {
            StatusTextBlock.Text = message;
            MessageBox.Show(this, message, "Проверка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static bool TryParsePositiveDouble(string value, out double result)
        {
            result = 0;
            if (string.IsNullOrWhiteSpace(value))
                return false;

            string normalized = value.Trim()
                .Replace(" ", string.Empty)
                .Replace(',', '.');

            return double.TryParse(
                       normalized,
                       NumberStyles.Number,
                       CultureInfo.InvariantCulture,
                       out result)
                   && !double.IsInfinity(result)
                   && !double.IsNaN(result)
                   && result > 0;
        }

        private static bool TryParseYear(string value, out int year)
        {
            return int.TryParse((value ?? string.Empty).Trim(), out year)
                   && year >= 1900
                   && year <= DateTime.Now.Year + 1;
        }
    }
}
