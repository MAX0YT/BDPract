using BDPract.Models;
using BDPract.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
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
using System.Xml.Linq;

namespace BDPract.Pages
{
    /// <summary>
    /// Логика взаимодействия для UserPage.xaml
    /// </summary>
    public partial class UserPage : Page
    {
        private User? _user;
        private JawPractContext _db;
        private bool _isTriedValidate;
        public UserPage(User? user)
        {
            InitializeComponent();
            _isTriedValidate = false;
            _db = Helper.GetContext();
            _user = user;
            cmbRole.ItemsSource = Roles();
            dpRegDate.SelectedDate = DateTime.Now;
            if (_user != null) FillUser();
        }
        public List<string> Roles()
        {
            List<string> str = _db.UserRoles.Select(pos => pos.Name).ToList();
            return str;
        }
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (Validate())
            {
                if (_user == null)
                {
                    CreateUser();
                }
                else
                {
                    UpdateUser();
                }
            }
            else
            {
                MessageBox.Show("Неверно введены данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void txtbSurname_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbName_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbPatronymic_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void cmbRole_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbLogin_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbPassword_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbEmail_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbPhone_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void dpRegDate_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }

        private void txtbMaxDisc_SelectionChanged(object sender, RoutedEventArgs e)
        {
            if (_isTriedValidate)
                Validate();
        }
        private bool Validate()
        {
            bool isValidated = true;
            _isTriedValidate = true;
            User user = new User();
            user.Surname = (txtbSurname.Text == "") ? null : txtbSurname.Text;
            user.Name = (txtbName.Text == "") ? null : txtbName.Text;
            user.Patronymic = txtbPatronymic.Text;
            user.Login = txtbLogin.Text;
            user.Password = txtbPassword.Text;
            string role = (string)cmbRole.SelectedItem;
            DateTime date = (DateTime)dpRegDate.SelectedDate;
            user.RegistrationDate = new DateOnly(date.Year, date.Month, date.Day);
            user.Phone = txtbPhone.Text;
            user.ContactEmail = txtbEmail.Text;
            string disc = (txtbMaxDisc.Text == "") ? "0" : txtbMaxDisc.Text;

            txtbWarning.Text = "";

            var context = new ValidationContext(user);
            var results = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
            if (!Validator.TryValidateObject(user, context, results, true))
            {
                foreach (var error in results)
                {
                    txtbWarning.Text += $"{error.ErrorMessage}\n";
                }
                isValidated = false;
            }

            if (!_db.UserRoles.Any(pos => pos.Name == role))
            {
                txtbWarning.Text += "Role has not founded\n";
                isValidated = false;
            }
            if (!decimal.TryParse(disc, out decimal discount))
            {
                txtbWarning.Text += "Discount is decimal\n";
                isValidated = false;
            }
            return isValidated;
        }
        public void FillUser()
        {
            txtbSurname.Text = _user.Surname;
            txtbName.Text = _user.Name;
            txtbPatronymic.Text = (_user.Patronymic == null) ? "" : _user.Patronymic;
            cmbRole.SelectedItem = _user.Role.Name;
            txtbLogin.Text = _user.Login;
            txtbPassword.Text = _user.Password;
            txtbEmail.Text = (_user.ContactEmail == null) ? "" : _user.ContactEmail;
            txtbPhone.Text = (_user.Phone == null) ? "" : _user.Phone;
            DateOnly donl = _user.RegistrationDate;
            dpRegDate.SelectedDate = new DateTime(donl.Year, donl.Month, donl.Day);
            txtbMaxDisc.Text = (_user.MaxDiscount == null) ? "" : $"{_user.MaxDiscount}";
        }
        private void CreateUser()
        {
            try
            {
                User newUser = new User();
                newUser.UserId = _db.Users.OrderBy(x => x.UserId).Last().UserId + 1;
                newUser.Surname = txtbSurname.Text;
                newUser.Name = txtbName.Text;
                newUser.Patronymic = (txtbPatronymic.Text == "") ? null : txtbPatronymic.Text;
                newUser.Login = txtbLogin.Text;
                newUser.Password = txtbPassword.Text;
                newUser.RoleId = _db.UserRoles.FirstOrDefault(s => s.Name == cmbRole.Text).RoleId;
                DateTime selectedDate = (DateTime)dpRegDate.SelectedDate;
                newUser.RegistrationDate = new DateOnly(selectedDate.Year, selectedDate.Month, selectedDate.Day);
                newUser.Phone = (txtbPhone.Text == "") ? null : txtbPhone.Text;
                newUser.ContactEmail = (txtbEmail.Text == "") ? null : txtbEmail.Text;
                newUser.MaxDiscount = (txtbMaxDisc.Text == "") ? null : decimal.Parse(txtbMaxDisc.Text);
                _db.Users.Add(newUser);
                _db.SaveChanges();
                MessageBox.Show("Пользователь успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information); ;
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void UpdateUser()
        {
            try
            {
                _user.Surname = txtbSurname.Text;
                _user.Name = txtbName.Text;
                _user.Patronymic = (txtbPatronymic.Text == "") ? null : txtbPatronymic.Text;
                _user.Login = txtbLogin.Text;
                _user.Password = txtbPassword.Text;
                _user.RoleId = _db.UserRoles.FirstOrDefault(s => s.Name == cmbRole.Text).RoleId;
                DateTime selectedDate = (DateTime)dpRegDate.SelectedDate;
                _user.RegistrationDate = new DateOnly(selectedDate.Year, selectedDate.Month, selectedDate.Day);
                _user.Phone = (txtbPhone.Text == "") ? null : txtbPhone.Text;
                _user.ContactEmail = (txtbEmail.Text == "") ? null : txtbEmail.Text;
                _user.MaxDiscount = (txtbMaxDisc.Text == "") ? null : decimal.Parse(txtbMaxDisc.Text);
                _db.SaveChanges();
                MessageBox.Show("Пользователь успешно изменён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information); ;
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка изменения пользователя: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
