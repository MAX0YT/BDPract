using BDPract.Models;
using BDPract.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserControl.xaml
    /// </summary>
    public partial class UserControl : Page
    {
        private User _user;
        private JawPractContext _db;
        private List<AppUser> _users;
        private List<AppUser> _changedUsers;
        public UserControl(User user)
        {
            _db = Helper.GetContext();
            _user = user;
            InitializeComponent();
            UpdateUsersList();
            lViewUsers.ItemsSource = _users;
            DataContext = this;
            cmbSorting.ItemsSource = SortingList();
            cmbFilter.ItemsSource = FilterList();
            UpdateList();
        }
        public string[] SortingList()
        {
            string[] strs = { "ID", "ФИО", "Должность", "Дата регистрации" };
            return strs;
        }
        public List<string> FilterList()
        {
            List<string> str = new List<string>();
            str.Add("");
            str.AddRange(_db.UserRoles.Select(pos => pos.Name).ToList());
            return str;
        }
        public void UpdateList()
        {
            _changedUsers = new List<AppUser>(_users);
            if ((string)cmbFilter.SelectedItem != "")
            {
                _changedUsers = _changedUsers.Where(us => us.Role == (string)cmbFilter.SelectedItem).ToList();
            }
            switch (cmbSorting.SelectedItem)
            {
                case "ФИО":
                    {
                        _changedUsers = _changedUsers.OrderBy(us => us.FIO).ToList();
                        break;
                    }
                case "Должность":
                    {
                        _changedUsers = _changedUsers.OrderBy(us => us.Role).ToList();
                        break;
                    }
                case "Дата регистрации":
                    {
                        _changedUsers = _changedUsers.OrderByDescending(us => us.RegDate).ToList();
                        break;
                    }
            }
            if (txtSearch.Text != "")
            {
                _changedUsers = _changedUsers.Where(us => us.FIO.Contains(txtSearch.Text) || us.Email.Contains(txtSearch.Text) || us.Phone.Contains(txtSearch.Text)).ToList();
            }
            lViewUsers.ItemsSource = _changedUsers;
            btnUser.Visibility = Visibility.Collapsed;
            btnDelUser.Visibility = Visibility.Collapsed;
        }
        private void txtSearch_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        private void cmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void cmbFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void lViewUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lViewUsers.SelectedIndex != -1)
            {
                btnUser.Visibility = Visibility.Visible;
                btnDelUser.Visibility = Visibility.Visible;
            }
            else
            {
                btnUser.Visibility = Visibility.Collapsed;
                btnDelUser.Visibility = Visibility.Collapsed;
            }
        }

        private void lViewUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            AppUser appUser = lViewUsers.SelectedItem as AppUser;
            if (appUser.user == _user)
                MessageBox.Show("Выбранный пользователь - вы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                NavigationService.Navigate(new UserPage(appUser.user));
        }

        private void btnAddUser_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserPage(null));
        }

        private void btnUser_Click(object sender, RoutedEventArgs e)
        {
            AppUser appUser = lViewUsers.SelectedItem as AppUser;
            if (appUser.user == _user)
                MessageBox.Show("Выбранный пользователь - вы", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            else
                NavigationService.Navigate(new UserPage(appUser.user));
        }

        private void btnAddNewUser_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UserPage(null));
        }

        private void btnDelUser_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppUser appUser = lViewUsers.SelectedItem as AppUser;
                _db.Users.Remove(appUser.user);
                _db.SaveChanges();
                MessageBox.Show("Пользователь успешно удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateUsersList();
                UpdateList();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdateUsersList();
            lViewUsers.ItemsSource = _users;
            UpdateList();
        }
        private void UpdateUsersList()
        {
            _users = _db.Users.Include(s => s.Role).OrderBy(s => s.UserId).Select(s => new AppUser
            {
                FIO = $"{s.Surname} {s.Name}" + ((s.Patronymic == null) ? "" : $" {s.Patronymic}"),
                Role = $"{s.Role.Name}",
                Login = $"{s.Login}",
                Password = $"{s.Password}",
                Phone = (s.Phone == null) ? "Нет номера" : s.Phone,
                Email = (s.ContactEmail == null) ? "Нет почты" : s.ContactEmail,
                RegDate = $"{s.RegistrationDate.Year}/{s.RegistrationDate.Month}/{s.RegistrationDate.Day}",
                MaxDisc = (s.MaxDiscount == null) ? "-" : $"{s.MaxDiscount}",
                user = s
            }).ToList();
        }
    }
}
