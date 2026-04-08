using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SecretariatApp
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            DGridEmployees.ItemsSource = SecretariatEntities.GetContext().Employees.ToList();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var employee = (sender as Button).DataContext as Employees;
            Manager.MainFrame.Navigate(new AddEditEmployeePage(employee));
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditEmployeePage(null));
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var employeesForRemoving = DGridEmployees.SelectedItems.Cast<Employees>().ToList();

            if (employeesForRemoving.Count == 0)
            {
                MessageBox.Show("Выберите сотрудников для удаления", "Внимание",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить {employeesForRemoving.Count()} сотрудников?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    SecretariatEntities.GetContext().Employees.RemoveRange(employeesForRemoving);
                    SecretariatEntities.GetContext().SaveChanges();
                    MessageBox.Show("Данные удалены!");
                    LoadEmployees();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                LoadEmployees();
            }
        }
    }
}