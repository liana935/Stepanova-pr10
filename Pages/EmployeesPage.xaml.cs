using ComputerCompany.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class EmployeesPage : Page
    {
        private pz5Entities1 db;
        private users _currentUser;

        public EmployeesPage()
        {
            InitializeComponent();
            db = new pz5Entities1();
        }

        public EmployeesPage(users user) : this()
        {
            _currentUser = user;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void LoadData()
        {
            try
            {
                // Загружаем сотрудников
                var employees = db.employees.ToList();

                // Загружаем должности
                var positions = employees.Select(e => e.position).Distinct().ToList();
                cmbPosition.Items.Clear();
                cmbPosition.Items.Add("Все должности");
                foreach (var pos in positions)
                {
                    if (!string.IsNullOrEmpty(pos))
                        cmbPosition.Items.Add(pos);
                }
                cmbPosition.SelectedIndex = 0;

                // Отображаем сотрудников
                ShowEmployees(employees);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void ShowEmployees(List<employees> employees)
        {
            try
            {
                var result = new List<dynamic>();

                foreach (var e in employees)
                {
                    var user = db.users.FirstOrDefault(u => u.id_employees == e.id_employees);
                    bool isActive = user?.is_active ?? false;

                    result.Add(new
                    {
                        Id = e.id_employees,
                        FullName = $"{e.last_name ?? ""} {e.first_name ?? ""}".Trim(),
                        Position = e.position ?? "Не указана",
                        Phone = e.phone ?? "Не указан",
                        IsActive = isActive,
                        IsActiveStatus = isActive ? "Активен" : "Неактивен",
                        IsActiveColor = isActive ? "Green" : "Red"
                    });
                }

                lvEmployees.ItemsSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка отображения: {ex.Message}");
            }
        }

        private void ApplyFilters()
        {
            try
            {
                var allEmployees = db.employees.ToList();
                var filtered = allEmployees;

                // Поиск по ФИО
                string search = txtSearch.Text?.Trim() ?? "";
                if (!string.IsNullOrWhiteSpace(search))
                {
                    filtered = filtered.Where(e =>
                        (e.last_name + " " + e.first_name).IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0
                    ).ToList();
                }

                // Фильтр по должности
                if (cmbPosition.SelectedItem != null && cmbPosition.SelectedItem.ToString() != "Все должности")
                {
                    string pos = cmbPosition.SelectedItem.ToString();
                    filtered = filtered.Where(e => e.position == pos).ToList();
                }

                ShowEmployees(filtered);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}");
            }
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbPosition_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void btnResetFilters_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Text = "";
            if (cmbPosition.Items.Count > 0)
                cmbPosition.SelectedIndex = 0;

            ShowEmployees(db.employees.ToList());
        }

        private void btnAddEmployee_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeeEditPage(_currentUser));
        }

        private void lvEmployees_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            try
            {
                if (lvEmployees.SelectedItem == null) return;

                dynamic selected = lvEmployees.SelectedItem;
                int empId = selected.Id;

                var employee = db.employees.FirstOrDefault(emp => emp.id_employees == empId);
                if (employee != null)
                {
                    NavigationService.Navigate(new EmployeeEditPage(_currentUser, employee));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}