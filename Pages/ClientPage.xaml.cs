using ComputerCompany.Models;
using ComputerCompany.Services;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ComputerCompany.Pages
{
    public partial class ClientPage : Page
    {
        private users _currentUser;

        public ClientPage()
        {
            InitializeComponent();
            _currentUser = null;
            DisplayWelcomeMessage();
        }

        public ClientPage(users user)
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
                txtWelcome.Text = $"{greeting}, {fullName}!\nЛичный кабинет клиента";
            }
            else
            {
                txtWelcome.Text = "Вы вошли как гость";
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthoPage());
        }
    }
}