using ComputerCompany.Models;
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace ComputerCompany.Pages
{
    public partial class EmployeeEditPage : Page
    {
        private pz5Entities1 db;
        private users _currentUser;
        private employees _currentEmployee;
        private bool isEditMode;

        public EmployeeEditPage(users user)
        {
            InitializeComponent();
            db = new pz5Entities1();
            _currentUser = user;
            isEditMode = false;
            txtPageTitle.Text = "Добавление сотрудника";
        }

        public EmployeeEditPage(users user, employees employee) : this(user)
        {
            _currentEmployee = employee;
            isEditMode = true;
            txtPageTitle.Text = "Редактирование сотрудника";
            LoadEmployeeData();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            txtLastName.Focus();
        }

        private void LoadEmployeeData()
        {
            if (_currentEmployee != null)
            {
                txtLastName.Text = _currentEmployee.last_name;
                txtFirstName.Text = _currentEmployee.first_name;
                txtPhone.Text = _currentEmployee.phone;

                foreach (ComboBoxItem item in cmbPosition.Items)
                {
                    if (item.Content.ToString() == _currentEmployee.position)
                    {
                        cmbPosition.SelectedItem = item;
                        break;
                    }
                }

                var user = db.users.FirstOrDefault(u => u.id_employees == _currentEmployee.id_employees);
                if (user != null)
                {
                    txtLogin.Text = user.login;
                    chkIsActive.IsChecked = user.is_active;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    cmbPosition.SelectedItem == null ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtLogin.Text))
                {
                    MessageBox.Show("Заполните все поля");
                    return;
                }

                if (!isEditMode && string.IsNullOrWhiteSpace(txtPassword.Password))
                {
                    MessageBox.Show("Введите пароль");
                    return;
                }

                var existingUser = db.users.FirstOrDefault(u => u.login == txtLogin.Text);
                if (existingUser != null && (!isEditMode || existingUser.id_employees != _currentEmployee?.id_employees))
                {
                    MessageBox.Show("Пользователь с таким логином уже существует");
                    return;
                }

                if (isEditMode)
                {
                    _currentEmployee.last_name = txtLastName.Text.Trim();
                    _currentEmployee.first_name = txtFirstName.Text.Trim();
                    _currentEmployee.position = (cmbPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
                    _currentEmployee.phone = txtPhone.Text.Trim();
                    _currentEmployee.login = txtLogin.Text.Trim();

                    // Обновляем пароль только если ввели новый
                    if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                    {
                        _currentEmployee.password = HashPassword(txtPassword.Password);
                    }

                    if (!ValidateEmployee(_currentEmployee)) return;

                    var user = db.users.FirstOrDefault(u => u.id_employees == _currentEmployee.id_employees);
                    if (user != null)
                    {
                        user.login = txtLogin.Text.Trim();
                        user.is_active = chkIsActive.IsChecked ?? true;

                        if (!string.IsNullOrWhiteSpace(txtPassword.Password))
                        {
                            user.password_hash = HashPassword(txtPassword.Password);
                        }
                    }
                }
                else
                {
                    var newEmployee = new employees
                    {
                        last_name = txtLastName.Text.Trim(),
                        first_name = txtFirstName.Text.Trim(),
                        position = (cmbPosition.SelectedItem as ComboBoxItem)?.Content.ToString(),
                        phone = txtPhone.Text.Trim(),
                        login = txtLogin.Text.Trim(),
                        password = HashPassword(txtPassword.Password)
                    };

                    if (!ValidateEmployee(newEmployee)) return;

                    db.employees.Add(newEmployee);
                    db.SaveChanges();

                    var newUser = new users
                    {
                        login = txtLogin.Text.Trim(),
                        password_hash = HashPassword(txtPassword.Password),
                        role = GetRoleFromPosition((cmbPosition.SelectedItem as ComboBoxItem)?.Content.ToString()),
                        id_employees = newEmployee.id_employees,
                        is_active = chkIsActive.IsChecked ?? true,
                        created_date = DateTime.Now
                    };

                    db.users.Add(newUser);
                }

                db.SaveChanges();
                MessageBox.Show("Сохранено!");
                NavigationService.Navigate(new EmployeesPage(_currentUser));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private string GetRoleFromPosition(string position)
        {
            switch (position?.ToLower())
            {
                case "администратор": return "admin";
                case "менеджер": return "manager";
                case "инженер": return "master";
                case "специалист": return "specialist";
                default: return "user";
            }
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeesPage(_currentUser));
        }

        private bool ValidateEmployee(employees employee)
        {
            var context = new ValidationContext(employee);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>(); 

            if (!Validator.TryValidateObject(employee, context, results, true))
            {
                string errors = "Ошибки валидации:\n";
                foreach (var error in results)
                {
                    errors += "• " + error.ErrorMessage + "\n";
                }
                MessageBox.Show(errors, "Проверка данных");
                return false;
            }
            return true;
        }
    }
}