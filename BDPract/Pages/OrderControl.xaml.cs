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
    /// Логика взаимодействия для OrderControl.xaml
    /// </summary>
    public partial class OrderControl : Page
    {
        private JawPractContext _db;
        private User _user;
        private List<AppOrder> _orders;
        private List<AppOrder> _changedOrders;
        public OrderControl(User user)
        {
            _db = Helper.GetContext();
            _user = user;
            InitializeComponent();
            UpdateOrderList();
            lViewOrders.ItemsSource = _orders;
            DataContext = this;
            cmbSorting.ItemsSource = SortingList();
            cmbFilter.ItemsSource = FilterList();
            UpdateList();
        }
        public string[] SortingList()
        {
            string[] strs = { "ID", "ФИО Менеджера", "ФИО Клиента", "Дата создания" };
            return strs;
        }
        public List<string> FilterList()
        {
            List<string> str = new List<string>();
            str.Add("");
            str.AddRange(_db.OrderTypes.Select(pos => pos.Name).ToList());
            return str;
        }
        public void UpdateList()
        {
            _changedOrders = new List<AppOrder>(_orders);
            if ((string)cmbFilter.SelectedItem != "")
            {
                _changedOrders = _changedOrders.Where(o => o.Type == (string)cmbFilter.SelectedItem).ToList();
            }
            switch (cmbSorting.SelectedItem)
            {
                case "ФИО Менеджера":
                    {
                        _changedOrders = _changedOrders.OrderBy(o => o.ManagerFIO).ToList();
                        break;
                    }
                case "ФИО Клиента":
                    {
                        _changedOrders = _changedOrders.OrderBy(o => o.ClientFIO).ToList();
                        break;
                    }
                case "Дата создания":
                    {
                        _changedOrders = _changedOrders.OrderByDescending(o => o.DateCreated).ToList();
                        break;
                    }
            }
            if (txtSearch.Text != "")
            {
                _changedOrders = _changedOrders.Where(o => o.OrderNum.Contains(txtSearch.Text) || o.ManagerFIO.Contains(txtSearch.Text) || o.ClientFIO.Contains(txtSearch.Text)).ToList();
            }
            lViewOrders.ItemsSource = _changedOrders;
            btnCancel.Visibility = Visibility.Collapsed;
            btnModification.Visibility = Visibility.Collapsed;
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

        private void lViewOrders_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnCancel.Visibility = Visibility.Collapsed;
            btnModification.Visibility = Visibility.Collapsed;
            if (lViewOrders.SelectedIndex != -1)
            {
                AppOrder appOrder = lViewOrders.SelectedItem as AppOrder;
                if (!(appOrder.Type == "Ремонт" && appOrder.Status == "Готов"))
                    btnCancel.Visibility = Visibility.Visible;
                if (!(appOrder.Type == "Продажа готового изделия" || appOrder.Status == "Новый"))
                    btnModification.Visibility = Visibility.Visible;
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppOrder appOrder = lViewOrders.SelectedItem as AppOrder;
                if (appOrder.Type == "Продажа готового изделия")
                {
                    foreach(var product in appOrder.Order.OrderItems)
                    {
                        _db.OrderItems
                            .Include(o => o.Product)
                            .First(o => o == product)
                            .Product.Quantity += product.Quantity;
                    }
                }
                else
                {
                    foreach (var material in appOrder.Order.OrderMaterials)
                    {
                        _db.OrderMaterials
                            .Include(o => o.Material)
                            .First(o => o == material)
                            .Material.Quantity += material.Quantity;
                    }
                }
                appOrder.Order.OrderStatusId = 5;
                _db.SaveChanges();
                MessageBox.Show("Заказ успешно отменён","Успех",MessageBoxButton.OK, MessageBoxImage.Information);
                UpdateOrderList();
                lViewOrders.ItemsSource = _orders;
                UpdateList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отмене заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrderList();
            lViewOrders.ItemsSource = _orders;
            UpdateList();
        }

        private void btnModification_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                AppOrder appOrder = lViewOrders.SelectedItem as AppOrder;
                appOrder.Order.OrderStatusId = 6;
                _db.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при изменении статуса заказа: {ex.Message}","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void UpdateOrderList()
        {
            _orders = _db.Orders
                .Include(o => o.Manager)
                .Include(o => o.Type)
                .Include(o => o.OrderStatus)
                .Include(o => o.Client)
                .Include(o => o.Master)
                .Include(o => o.OrderMaterials)
                .Include(o => o.OrderItems)
                .OrderBy(o => o.OrderId)
                .Where(o => o.OrderStatus.Name == "Новый" || o.OrderStatus.Name == "Готов")
                .Select(o => new AppOrder
                {
                    OrderNum = o.OrderNumber,
                    ManagerFIO = o.Manager.Surname + " " + o.Manager.Name + " " + ((o.Manager.Patronymic == null) ? "" : (" " + o.Manager.Patronymic)),
                    Type = o.Type.Name,
                    Status = o.OrderStatus.Name,
                    ClientFIO = o.Client.Surname + " " + o.Client.Name + " " + ((o.Client.Patronymic == null) ? "" : (" " + o.Client.Patronymic)),
                    MasterFIO = (o.Master == null) ? "-" : o.Master.Surname + " " + o.Master.Name + " " + ((o.Master.Patronymic == null) ? "" : (" " + o.Master.Patronymic)),
                    DateCreated = $"{o.DateCreated.Year.ToString("D4")}-{o.DateCreated.Month.ToString("D2")}-{o.DateCreated.Day.ToString("D2")}",
                    Prepayment = $"{o.Prepayment}",
                    Order = o
                }).ToList();
        }
    }
}
