using ComputerCompany.Models;
using ComputerCompany.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class SpecialistPage : Page
    {
        private users _currentUser;

        public SpecialistPage()
        {
            InitializeComponent();
            _currentUser = null;
            DisplayWelcomeMessage();
        }

        public SpecialistPage(users user)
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
                txtWelcome.Text = $"{greeting}, {fullName}!\nВаша роль: Специалист";
            }
            else
            {
                txtWelcome.Text = "Панель специалиста";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthoPage());
        }
    }
}