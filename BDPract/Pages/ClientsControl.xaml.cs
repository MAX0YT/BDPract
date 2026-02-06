using BDPract.Models;
using BDPract.Services;
using Microsoft.EntityFrameworkCore;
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
    /// Логика взаимодействия для ClientsControl.xaml
    /// </summary>
    public partial class ClientsControl : Page
    {
        private JawPractContext _db;
        private User _user;
        private List<AppClient> _clients;
        private List<AppClient> _changedClients;
        public ClientsControl(User user)
        {
            _db = Helper.GetContext();
            _user = user;
            InitializeComponent();
            UpdateClientList();
            lViewClients.ItemsSource = _clients;
            DataContext = this;
            cmbSorting.ItemsSource = SortingList();
            UpdateList();
        }
        public string[] SortingList()
        {
            string[] strs = { "ID", "ФИО", "Почта"};
            return strs;
        }
        public void UpdateList()
        {
            _changedClients = new List<AppClient>(_clients);
            switch (cmbSorting.SelectedItem)
            {
                case "ФИО":
                    {
                        _changedClients = _changedClients.OrderBy(o => o.FIO).ToList();
                        break;
                    }
                case "Почта":
                    {
                        _changedClients = _changedClients.OrderBy(o => o.Email).ToList();
                        break;
                    }
            }
            if (txtSearch.Text != "")
            {
                _changedClients = _changedClients.Where(o => o.FIO.Contains(txtSearch.Text) || o.Phone.Contains(txtSearch.Text) || o.Email.Contains(txtSearch.Text)).ToList();
            }
            lViewClients.ItemsSource = _changedClients;
            btnDel.Visibility = Visibility.Collapsed;
        }
        private void txtSearch_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateList();
        }

        private void cmbSorting_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateList();
        }

        private void lViewClients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lViewClients.SelectedIndex != -1)
                btnDel.Visibility= Visibility.Visible;
            else
                btnDel.Visibility= Visibility.Collapsed;
        }

        private void btnDel_Click(object sender, RoutedEventArgs e)
        {
            AppClient appClient = lViewClients.SelectedItem as AppClient;
            try
            {
                _db.Clients.Remove(appClient.Client);
                _db.SaveChanges();
                MessageBox.Show("Успешное удаление клиента","Успех",MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateClientList();
                lViewClients.ItemsSource = _clients;
                UpdateList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении клиента: {ex.Message}","Ошибка",MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            UpdateClientList();
            lViewClients.ItemsSource = _clients;
            UpdateList();
        }
        private void UpdateClientList()
        {
            _clients = _db
                .Clients
                .OrderBy(c => c.ClientId)
                .Select(c => new AppClient
                {
                    FIO = c.Surname + " " + c.Name + ((c.Patronymic == null) ? "" : (" " + c.Patronymic)),
                    Phone = c.Phone,
                    Email = (c.Email == null) ? "-" : c.Email,
                    Client = c
                }).ToList();
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            UpdateClientList();
            lViewClients.ItemsSource = _clients;
            UpdateList();
        }

        private void btnCreate_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateClient(_user));
        }
    }
}
