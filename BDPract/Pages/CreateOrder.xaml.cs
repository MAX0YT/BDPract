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
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.RegularExpressions;
using System.DirectoryServices.ActiveDirectory;

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для CreateOrder.xaml
    /// </summary>
    public partial class CreateOrder : Page
    {
        private JawPractContext _db;
        private User _user;
        private bool _isTriedValidate;
        private List<OrderItem> _items;
        private List<OrderMaterial> _materials;
        public CreateOrder(User user)
        {
            _user = user;
            _db = Helper.GetContext();
            _items = new List<OrderItem>();
            _materials = new List<OrderMaterial>();
            InitializeComponent();
            cmbClient.ItemsSource = Clients();
            cmbOrderType.ItemsSource = OrderTypes();
            cmbProducts.ItemsSource = Products();
            cmbMaterials.ItemsSource = Materials();
            _isTriedValidate = false;
        }
        private List<string> Clients()
        {
            var clients = new List<string>();
            clients.AddRange(_db.Clients.Select(cl => $"{cl.Phone} {cl.Surname} {cl.Name}" + ((cl.Patronymic == null) ? "" : $" { cl.Patronymic}")));
            return clients;
        }
        private List<string> OrderTypes()
        {
            var types = new List<string>();
            types.AddRange(_db.OrderTypes.Select(or => or.Name));
            return types;
        }
        private List<string> Products()
        {
            var products = new List<string>();
            products.AddRange(_db.Products.Select(pr => $"{pr.Article} {pr.Name}"));
            return products;
        }
        private List<string> Materials()
        {
            var materials = new List<string>();
            materials.AddRange(_db.Materials.Select(pr => $"{pr.Article} {pr.Name}"));
            return materials;
        }
        private void cmbClient_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }
        private void cmbClient_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (cmbClient.Text != "")
            {
                cmbClient.ItemsSource = Clients().Where(cl => cl.Contains(cmbClient.Text)).ToList();
            }
            else
            {
                cmbClient.ItemsSource = Clients();
            }
        }

        private void cmbOrderType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
            switch (cmbOrderType.SelectedItem)
            {
                case ("Продажа готового изделия"):
                    {
                        ShowProductFields();
                        break;
                    }
                case ("Изготовление на заказ"):
                    {
                        ShowMaterialFields();
                        break;
                    }
                case ("Ремонт"):
                    {
                        ShowMaterialFields();
                        break;
                    }
                default:
                    {
                        HideMaterialFields();
                        HideProductFields();
                        break;
                    }
            }
            CalculateFullPrice();
        }

        private void cmbProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((string)cmbProducts.SelectedItem == null) return;
            var product = _db.Products.ToList().FirstOrDefault(pr => pr.Article == ((string)cmbProducts.SelectedItem).Split()[0]);
            if (product != null)
            {
                txtUnit.Text = "шт.";
            }
        }
        private void cmbProducts_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (cmbProducts.Text != "")
            {
                cmbProducts.ItemsSource = Products().Where(cl => cl.Contains(cmbProducts.Text)).ToList();
            }
            else
            {
                cmbProducts.ItemsSource = Products();
            }
            var tb = (TextBox)e.OriginalSource;
            if (tb.SelectionStart != 0)
            {
                cmbProducts.SelectedItem = null;
            }
        }

        private void cmbMaterials_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((string)cmbMaterials.SelectedItem == null) return;
            var material = _db.Materials.Include(t => t.Unit).ToList().FirstOrDefault(mt => mt.Article == ((string)cmbMaterials.SelectedItem).Split()[0]);
            if (material != null)
            {
                txtUnit.Text = material.Unit.Name;
            }
        }
        private void cmbMaterials_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (cmbMaterials.Text != "")
            {
                cmbMaterials.ItemsSource = Materials().Where(cl => cl.Contains(cmbMaterials.Text)).ToList();
            }
            else
            {
                cmbMaterials.ItemsSource = Materials();
            }
            var tb = (TextBox)e.OriginalSource;
            if (tb.SelectionStart != 0)
            {
                cmbMaterials.SelectedItem = null;
            }
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
            if ((string)cmbOrderType.SelectedItem == "Продажа готового изделия")
            {
                var product = _db.Products.ToList().FirstOrDefault(pr => pr.Article == ((string)cmbProducts.SelectedItem).Split(' ')[0]);
                if (product != null)
                {
                    if (int.TryParse(txtbQuantity.Text, out int quantity))
                    {
                        if (quantity <= product.Quantity)
                        {
                            if (!_items.Exists(i => i.Product == product))
                            {
                                var orderItem = new OrderItem()
                                {
                                    ProductId = product.ProductId,
                                    Product = product,
                                    Quantity = quantity
                                };
                                _items.Add(orderItem);
                                UpdateList();
                                CalculateFullPrice();
                            }
                            else
                            {
                                _items.First(i => i.Product == product).Quantity = quantity;
                                UpdateList();
                                CalculateFullPrice();
                            }
                        }
                        else
                            MessageBox.Show("Недостаточно продукта на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                        MessageBox.Show("Количество неверно указано", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                    MessageBox.Show("Товар не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else if ((string)cmbOrderType.SelectedItem == "Изготовление на заказ" || (string)cmbOrderType.SelectedItem == "Ремонт")
            {
                var material = _db.Materials.Include(t => t.Unit).ToList().FirstOrDefault(mt => mt.Article == ((string)cmbMaterials.SelectedItem).Split(' ')[0]);
                if (material != null)
                {
                    if (isDecimal(txtbQuantity.Text, 10,2))
                    {
                        var quantity = Convert.ToDecimal(txtbQuantity.Text);
                        if (quantity <= material.Quantity)
                        {
                            if (!_materials.Exists(mt => mt.Material == material))
                            {
                                var orderMaterial = new OrderMaterial()
                                {
                                    MaterialId = material.MaterialId,
                                    Material = material,
                                    Quantity = quantity
                                };
                                _materials.Add(orderMaterial);
                                UpdateList();
                                CalculateFullPrice();
                            }
                            else
                            {
                                _materials.First(m => m.Material == material).Quantity = quantity;
                                UpdateList();
                                CalculateFullPrice();
                            }
                        }
                        else
                            MessageBox.Show("Недостаточно материала на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                        MessageBox.Show("Количество неверно указано", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                    MessageBox.Show("Материал не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dpExpected_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbAddress_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbPrepayment_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbDiscount_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                if (Validate())
                    CalculatePrice();
                else
                    txtPrice.Text = "Цена:";
        }

        private void btnCreateOrder_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                try
                {
                    DateTime now = DateTime.Now;
                    DateTime expected = (DateTime)dpExpected.SelectedDate;
                    int orderID = _db.Orders.ToList().OrderBy(od => od.OrderId).Last().OrderId + 1;
                    string orderNumber = OrderNumber();
                    int typeID = _db.OrderTypes.ToList().First(ot => ot.Name == (string)cmbOrderType.SelectedItem).TypeId;
                    int clientID = _db.Clients.ToList().First(cl => cl.Phone == ((string)cmbClient.SelectedItem).Split()[0]).ClientId;
                    int managerID = _user.UserId;
                    int orderStatusID = 1;
                    DateOnly dateCreated = new DateOnly(now.Year, now.Month, now.Day);
                    DateOnly dateExpected = new DateOnly(expected.Year, expected.Month, expected.Day);
                    string? diliveryAddress = (txtbAddress.Text == "") ? null : txtbAddress.Text;
                    decimal prePayment = decimal.Parse(txtbPrepayment.Text);
                    decimal discount = decimal.Parse(txtbDiscount.Text);
                    string? notes = (txtbNotes.Text == "") ? null : txtbNotes.Text;
                    Order newOrder = new Order()
                    {
                        OrderId = orderID,
                        OrderNumber = orderNumber,
                        TypeId = typeID,
                        ClientId = clientID,
                        ManagerId = managerID,
                        OrderStatusId = orderStatusID,
                        DateCreated = dateCreated,
                        DateExpected = dateExpected,
                        DeliveryAddress = diliveryAddress,
                        Prepayment = prePayment,
                        ManagerDiscount = discount,
                        Notes = notes
                    };
                    _db.Orders.Add(newOrder);
                    try
                    {
                        if ((string)cmbOrderType.SelectedItem == "Продажа готового изделия")
                        {
                            int lastId = _db.OrderItems.ToList().OrderBy(oi => oi.OrderItemId).Last().OrderItemId;
                            List<OrderItem> items = new List<OrderItem>();
                            foreach(var item in _items)
                            {
                                items.Add(new OrderItem()
                                {
                                    OrderItemId = lastId + 1,
                                    OrderId = orderID,
                                    ProductId = item.ProductId,
                                    Quantity = item.Quantity
                                });
                                lastId++;
                                item.Product.Quantity -= item.Quantity;
                            }
                            _db.OrderItems.AddRange(items);
                            _db.SaveChanges();
                        }
                        else if ((string)cmbOrderType.SelectedItem == "Изготовление на заказ" || (string)cmbOrderType.SelectedItem == "Ремонт")
                        {
                            int lastId = _db.OrderMaterials.ToList().OrderBy(oi => oi.OrderMaterialId).Last().OrderMaterialId;
                            List<OrderMaterial> materials = new List<OrderMaterial>();
                            foreach (var material in _materials)
                            {
                                materials.Add(new OrderMaterial()
                                {
                                    OrderMaterialId = lastId + 1,
                                    OrderId = orderID,
                                    MaterialId = material.MaterialId,
                                    Quantity = material.Quantity
                                });
                                lastId++;
                                material.Material.Quantity -= material.Quantity;
                            }
                            _db.OrderMaterials.AddRange(materials);
                            _db.SaveChanges();
                        }
                        MessageBox.Show("Заказ успешно создан", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        NavigationService.GoBack();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при создании объектов заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при создании заказа: {ex.Message}","Ошибка",MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnNewClient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CreateClient(_user));
        }

        private void miDelProduct_Click(object sender, RoutedEventArgs e)
        {
            if (lbProducts.SelectedItem != null)
            {
                _items.Remove(_items.First(i => i.Product.Article == ((string)lbProducts.SelectedItem).Split()[1]));
            }
            UpdateList();
        }

        private void miDelMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (lbMaterials.SelectedItem != null)
            {
                _materials.Remove(_materials.First(m => m.Material.Article == ((string)lbMaterials.SelectedItem).Split()[1]));
            }
            UpdateList();
        }
        private void ShowProductFields()
        {
            HideMaterialFields();
            txtbProduct.Visibility = Visibility.Visible;
            txtQuantity.Visibility = Visibility.Visible;
            cmbProducts.Visibility = Visibility.Visible;
            txtbQuantity.Visibility = Visibility.Visible;
            btnAdd.Visibility = Visibility.Visible;
            lbProducts.Visibility = Visibility.Visible;
            txtbFullPrice.Visibility = Visibility.Visible;
            txtUnit.Visibility = Visibility.Visible;
        }
        private void ShowMaterialFields()
        {
            HideProductFields();
            txtbMaterial.Visibility = Visibility.Visible;
            txtQuantity.Visibility = Visibility.Visible;
            cmbMaterials.Visibility = Visibility.Visible;
            txtbQuantity.Visibility = Visibility.Visible;
            btnAdd.Visibility = Visibility.Visible;
            lbMaterials.Visibility = Visibility.Visible;
            txtbFullPrice.Visibility = Visibility.Visible;
            txtUnit.Visibility = Visibility.Visible;
        }
        private void HideProductFields()
        {
            txtbProduct.Visibility = Visibility.Collapsed;
            txtQuantity.Visibility = Visibility.Collapsed;
            cmbProducts.Visibility = Visibility.Collapsed;
            txtbQuantity.Visibility = Visibility.Collapsed;
            btnAdd.Visibility = Visibility.Collapsed;
            lbProducts.Visibility = Visibility.Collapsed;
            txtbFullPrice.Visibility = Visibility.Collapsed;
            txtUnit.Visibility = Visibility.Collapsed;
        }
        private void HideMaterialFields()
        {
            txtbMaterial.Visibility = Visibility.Collapsed;
            txtQuantity.Visibility = Visibility.Collapsed;
            cmbMaterials.Visibility = Visibility.Collapsed;
            txtbQuantity.Visibility = Visibility.Collapsed;
            btnAdd.Visibility = Visibility.Collapsed;
            lbMaterials.Visibility = Visibility.Collapsed;
            txtbFullPrice.Visibility = Visibility.Collapsed;
            txtUnit.Visibility = Visibility.Collapsed;
        }
        private void UpdateList()
        {
            if ((string)cmbOrderType.SelectedItem == "Продажа готового изделия")
            {
                lbProducts.Items.Clear();
                foreach (OrderItem item in _items)
                {
                    lbProducts.Items.Add($"{item.Quantity}x {item.Product.Article}");
                }
            }
            else if ((string)cmbOrderType.SelectedItem == "Изготовление на заказ" || (string)cmbOrderType.SelectedItem == "Ремонт")
            {
                lbMaterials.Items.Clear();
                foreach (OrderMaterial material in _materials)
                {
                    lbMaterials.Items.Add($"{material.Quantity}x {material.Material.Article}");
                }
            }
        }
        private bool Validate()
        {
            _isTriedValidate = true;
            string warningText = "";
            bool isValidated = true;
            string client = (string)cmbClient.SelectedItem;
            DateTime? expectedDate = dpExpected.SelectedDate;
            string prePayment = txtbPrepayment.Text;
            string discount = txtbDiscount.Text;

            if (client == "" || client == null)
            {
                isValidated = false;
                warningText += "Клиент не выбран\n";
            }
            else
            {
                if (!_db.Clients.ToList().Exists(cl => cl.Phone == client.Split()[0]))
                {
                    isValidated = false;
                    warningText += "Клиент не найден\n";
                }
            }
            if (cmbOrderType.SelectedItem == null)
            {
                isValidated = false;
                warningText += "Тип не выбран\n";
            }
            else
            {
                if (!_db.OrderTypes.ToList().Exists(or => or.Name == (string)cmbOrderType.SelectedItem))
                {
                    isValidated = false;
                    warningText += "Тип не найден\n";
                }
                else
                {
                    if ((string)cmbOrderType.SelectedItem == "Продажа готового изделия" && _items.Count == 0)
                    {
                        isValidated = false;
                        warningText += "Продукты не выбраны\n";
                    }
                    else if ((string)cmbOrderType.SelectedItem == "Изготовление на заказ" && _materials.Count == 0)
                    {
                        isValidated = false;
                        warningText += "Материалы не выбраны\n";
                    }
                }
            }
            if (expectedDate == null)
            {
                isValidated = false;
                warningText += "Дата не выбрана\n";
            }
            if (expectedDate <= DateTime.Now)
            {
                isValidated = false;
                warningText += "Дата должна быть в будущем\n";
            }
            if (!isDecimal(prePayment, 10, 2))
            {
                isValidated = false;
                warningText += "Предоплата неправильного типа\n";
            }
            if (!isDecimal(discount, 5, 2))
            {
                isValidated = false;
                warningText += "Скидка неправильного типа\n";
            }
            else
            {
                decimal dec = Decimal.Parse(discount);
                if (dec > _user.MaxDiscount)
                {
                    isValidated = false;
                    warningText += "Скидка слишком большая\n";
                }
            }
            if (!isValidated)
            {
                txtbNotes.Visibility = Visibility.Collapsed;
                txtNotes.Visibility = Visibility.Collapsed;
            }
            else
            {
                txtbNotes.Visibility = Visibility.Visible;
                if (txtbNotes.Text == "")
                {
                    txtNotes.Visibility = Visibility.Visible;
                }
                else
                {
                    txtNotes.Visibility = Visibility.Collapsed;
                }
            }
                txtbWarning.Text = warningText;
            return isValidated;
        }
        private bool isDecimal(string str, int before, int after)
        {
            string pattern = $@"^\d{{1,{before}}}(\.\d{{1,{after}}})?$";
            return Regex.IsMatch(str, pattern);
        }
        private string OrderNumber()
        {
            string orderNumber = "";
            var orders = _db.Orders.ToList().OrderBy(or => or.OrderNumber);
            string lastOrderNumber = orders.Last().OrderNumber;
            string[] lastOrderNumberParts = lastOrderNumber.Split("-");
            DateTime now = DateTime.Now;
            if (new DateOnly(int.Parse(lastOrderNumberParts[1]), int.Parse(lastOrderNumberParts[2]), int.Parse(lastOrderNumberParts[3])) >= new DateOnly(now.Year, now.Month, now.Day))
            {
                lastOrderNumberParts[4] = $"{(int.Parse(lastOrderNumberParts[4]) + 1).ToString("D3")}";
                orderNumber = string.Join("-", lastOrderNumberParts);
            }
            else
            {
                orderNumber = $"ORD-{now.Year.ToString("D4")}-{now.Month.ToString("D2")}-{now.Day.ToString("D2")}-001";
            }
            return orderNumber;
        }

        private void txtbNotes_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (txtbNotes.Text == "")
            {
                txtNotes.Visibility = Visibility.Visible;
            }
            else
            {
                txtNotes.Visibility= Visibility.Collapsed;
            }
        }
        private decimal CalculateFullPrice()
        {
            if ((string)cmbOrderType.SelectedItem == "Продажа готового изделия")
            {
                decimal sum = 0;
                foreach (var item in _items)
                {
                    decimal discount = 0;
                    if (item.Product.Discount != null)
                        discount = (decimal)item.Product.Discount;
                    sum += item.Product.PurchasePrice * (1 - (discount / 100)) * item.Quantity;
                }
                txtbFullPrice.Text = $"Полная стоимость: {sum}";
                return sum;
            }
            else if ((string)cmbOrderType.SelectedItem == "Изготовление на заказ" || (string)cmbOrderType.SelectedItem == "Ремонт")
            {
                decimal sum = 0;
                if ((string)cmbOrderType.SelectedItem == "Ремонт")
                    sum += 2500;
                foreach (var material in _materials)
                {
                    sum += material.Material.PurchasePrice * material.Quantity;
                }
                txtbFullPrice.Text = $"Полная стоимость: {sum}";
                return sum;
            }
            return 0;
        }
        private void CalculatePrice()
        {
            decimal price = CalculateFullPrice();
            price = price * (1 - decimal.Parse(txtbDiscount.Text)/100) - decimal.Parse(txtbPrepayment.Text);
            txtPrice.Text = $"Цена: " + String.Format("{0:F2}", price);
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            cmbClient.ItemsSource = Clients();
        }
    }
}
