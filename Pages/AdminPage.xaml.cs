using ComputerCompany.Models;
using ComputerCompany.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class AdminPage : Page
    {
        private users _currentUser;

        public AdminPage()
        {
            InitializeComponent();
            _currentUser = null;
            DisplayWelcomeMessage();
        }

        public AdminPage(users user)
        {
            InitializeComponent();
            _currentUser = user;
            DisplayWelcomeMessage();
        }

        private void DisplayWelcomeMessage()
        {
            if (_currentUser != null)
            {
                string greeting = UserHelper.GetTimeOfDayGreeting();
                string fullName = UserHelper.GetFullUserName(_currentUser);
                txtWelcome.Text = $"{greeting}, {fullName}!\nВаша роль: Администратор";
            }
            else
            {
                txtWelcome.Text = "Панель администратора";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthoPage());
        }
        private void btnManageEmployees_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new EmployeesPage(_currentUser));
        }
    }
}