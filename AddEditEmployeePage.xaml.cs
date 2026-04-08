using System;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace SecretariatApp
{
    public partial class AddEditEmployeePage : Page
    {
        private Employees _currentEmployee = new Employees();
        private bool _isEditMode = false;

        public AddEditEmployeePage(Employees selectedEmployee)
        {
            InitializeComponent();

            if (selectedEmployee != null)
            {
                _currentEmployee = selectedEmployee;
                _isEditMode = true;
                LoadEmployeeData();
            }
        }

        private void LoadEmployeeData()
        {
            TbLastName.Text = _currentEmployee.last_name;
            TbFirstName.Text = _currentEmployee.first_name;
            TbPatronymic.Text = _currentEmployee.patronymic;
            TbPosition.Text = _currentEmployee.position;
            TbDepartment.Text = _currentEmployee.department;
            TbPhone.Text = _currentEmployee.phone;
            TbEmail.Text = _currentEmployee.email;
            if (_currentEmployee.hire_date.HasValue)
                DpHireDate.SelectedDate = _currentEmployee.hire_date.Value;
        }

        private void SaveEmployeeData()
        {
            _currentEmployee.last_name = TbLastName.Text.Trim();
            _currentEmployee.first_name = TbFirstName.Text.Trim();
            _currentEmployee.patronymic = TbPatronymic.Text.Trim();
            _currentEmployee.position = TbPosition.Text.Trim();
            _currentEmployee.department = TbDepartment.Text.Trim();
            _currentEmployee.phone = TbPhone.Text.Trim();
            _currentEmployee.email = TbEmail.Text.Trim();
            _currentEmployee.hire_date = DpHireDate.SelectedDate;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(TbLastName.Text))
                errors.AppendLine("• Укажите фамилию");
            if (string.IsNullOrWhiteSpace(TbFirstName.Text))
                errors.AppendLine("• Укажите имя");
            if (string.IsNullOrWhiteSpace(TbPosition.Text))
                errors.AppendLine("• Укажите должность");
            if (string.IsNullOrWhiteSpace(TbPhone.Text))
                errors.AppendLine("• Укажите телефон");
            
            if (!IsValidEmail(TbEmail.Text))
                errors.AppendLine("• Укажите корректный email");

            if (errors.Length > 0)
            {
                MessageBox.Show($"Заполните поля:\n{errors}", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SaveEmployeeData();

            if (!_isEditMode)
            {
                SecretariatEntities.GetContext().Employees.Add(_currentEmployee);
            }

            try
            {
                SecretariatEntities.GetContext().SaveChanges();
                MessageBox.Show("Информация сохранена!", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}