using ComputerCompany.Models;
using ComputerCompany.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class MasterPage : Page
    {
        private users _currentUser;

        public MasterPage()
        {
            InitializeComponent();
            _currentUser = null;
            DisplayWelcomeMessage();
        }

        public MasterPage(users user)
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
                txtWelcome.Text = $"{greeting}, {fullName}!\nВаша роль: Инженер";
            }
            else
            {
                txtWelcome.Text = "Панель инженера";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthoPage());
        }
    }
}