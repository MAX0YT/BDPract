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
using BDPract.Models;
using BDPract.Services;

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для Autho.xaml
    /// </summary>
    public partial class Autho : Page
    {
        private AuthoService _authoService;
        public Autho(AuthoService authoService)
        {
            _authoService = authoService;
            InitializeComponent();
        }

        private void btnEnter_CLick(object sender, RoutedEventArgs e)
        {
            string login = txtbLogin.Text;
            string password = pswbPassword.Password;
            User? user = new User();
            if (_authoService.TryAutho(login, password, out user))
            {
                MessageBox.Show("Успешный вход в аккаунт!", "Вход", MessageBoxButton.OK, MessageBoxImage.Information);
                NavigationService.Navigate(new Client(user));
            }
            else
            {
                MessageBox.Show("Неверно введены логин/пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
