using BDPract.Models;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class Client : Page
    {
        private User _user;

        public Client(User user)
        {
            _user = user;
            InitializeComponent();
            string patronymic = (user.Patronymic == null) ? string.Empty : user.Patronymic;
            tbUserWelcome.Text = $"Добро пожаловать {user.Surname} {user.Name} {patronymic}";
            tbUserRole.Text = $"Вы зашли под ролью: {user.Role.Name}";
            switch(user.Role.Name)
            {
                case "Администратор": ActiveAdminButtons(); break;
                case "Менеджер по продажам": ActiveManagerButtons(); break;
                case "Ювелир-мастер": ActiveMasterButtons(); break;
            }
        }
        private void ActiveAdminButtons()
        {
            btnUserControl.Visibility = Visibility.Visible;
            btnOrderControl.Visibility = Visibility.Visible;
            btnClientControl.Visibility = Visibility.Visible;
        }
        private void ActiveManagerButtons()
        {
            btnCreateOrder.Visibility = Visibility.Visible;
            btnCreateClient.Visibility = Visibility.Visible;
        }
        private void ActiveMasterButtons()
        {

        }

        private void btnUserControl_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserControl(_user));
        }

        private void btnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateOrder(_user));
        }

        private void btnCreateClient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateClient(_user));
        }

        private void btnOrderControl_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderControl(_user));
        }

        private void btnClientControl_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ClientsControl(_user));
        }
    }
}
