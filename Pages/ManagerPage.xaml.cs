using ComputerCompany.Models;
using ComputerCompany.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class ManagerPage : Page
    {
        private users _currentUser;

        public ManagerPage()
        {
            InitializeComponent();
            _currentUser = null;
            DisplayWelcomeMessage();
        }

        public ManagerPage(users user)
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
                txtWelcome.Text = $"{greeting}, {fullName}!\nВаша роль: Менеджер";
            }
            else
            {
                txtWelcome.Text = "Панель менеджера";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthoPage());
        }
    }
}